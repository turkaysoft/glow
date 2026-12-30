using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Glow
{
    // Current device instances, not stale driver-store or disconnected records.
    internal static class GlowPnpNative
    {
        private const uint DIGCF_PRESENT = 2, DIGCF_ALLCLASSES = 4;
        private const int ERROR_INSUFFICIENT_BUFFER = 122, ERROR_NO_MORE_ITEMS = 259;
        private static readonly Guid DeviceProperties = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0");
        private static readonly Guid DriverProperties = new Guid("a8b865dd-2e3d-4094-ad97-e593a70c75d6");
        private static readonly Guid BluetoothClass = new Guid("e0cbf06c-cd8b-4647-bb8a-263b43f0f974");
        private static readonly Guid BluetoothRadioProperties = new Guid("a92f26ca-eda7-4b1d-9db2-27b68aa5a2eb");

        [StructLayout(LayoutKind.Sequential)]
        private struct DeviceInfo
        {
            internal uint Size;
            internal Guid ClassGuid;
            internal uint DevInst;
            internal UIntPtr Reserved;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct PropertyKey
        {
            internal Guid FormatId;
            internal uint PropertyId;
            internal PropertyKey(Guid format, uint id) { FormatId = format; PropertyId = id; }
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr SetupDiGetClassDevsW(IntPtr classGuid, string enumerator, IntPtr parent, uint flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr SetupDiGetClassDevsW(ref Guid classGuid, string enumerator, IntPtr parent, uint flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("setupapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiEnumDeviceInfo(IntPtr list, uint index, ref DeviceInfo info);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiGetDeviceInstanceIdW(IntPtr list, ref DeviceInfo info, StringBuilder id, uint length, out uint required);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiGetDevicePropertyW(IntPtr list, ref DeviceInfo info, ref PropertyKey key, out uint type, [Out] byte[] buffer, uint length, out uint required, uint flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("setupapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr list);

        internal static GlowStartupData.PropertyRow[] Read(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            IntPtr list = SetupDiGetClassDevsW(IntPtr.Zero, null, IntPtr.Zero, DIGCF_PRESENT | DIGCF_ALLCLASSES);
            if (list == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error());
            try
            {
                var rows = new List<GlowStartupData.PropertyRow>();
                var identities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var buffer = new byte[4096];
                for (uint index = 0; ; index++)
                {
                    token.ThrowIfCancellationRequested();
                    var info = new DeviceInfo { Size = (uint)Marshal.SizeOf(typeof(DeviceInfo)) };
                    if (!SetupDiEnumDeviceInfo(list, index, ref info))
                    {
                        int error = Marshal.GetLastWin32Error();
                        if (error != ERROR_NO_MORE_ITEMS) throw new Win32Exception(error);
                        break;
                    }
                    string identity = ReadInstanceId(list, ref info);
                    if (identity.Length == 0 || !identities.Add(identity)) throw new InvalidOperationException("Invalid device identity.");
                    var values = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
                    {
                        ["DeviceID"] = identity,
                        ["FriendlyName"] = ReadProperty(list, ref info, DeviceProperties, 14, buffer),
                        ["DeviceName"] = ReadProperty(list, ref info, DeviceProperties, 2, buffer),
                        ["Manufacturer"] = ReadProperty(list, ref info, DeviceProperties, 13, buffer),
                        ["DriverProviderName"] = ReadProperty(list, ref info, DriverProperties, 9, buffer),
                        ["DriverVersion"] = ReadProperty(list, ref info, DriverProperties, 3, buffer),
                        ["DriverDate"] = ReadProperty(list, ref info, DriverProperties, 2, buffer),
                        ["InfName"] = ReadProperty(list, ref info, DriverProperties, 5, buffer),
                        ["HardWareID"] = ReadProperty(list, ref info, DeviceProperties, 3, buffer),
                        ["ClassGuid"] = ReadProperty(list, ref info, DeviceProperties, 10, buffer),
                        ["DeviceClass"] = ReadProperty(list, ref info, DeviceProperties, 9, buffer)
                    };
                    rows.Add(new GlowStartupData.PropertyRow(values));
                }
                return rows.ToArray();
            }
            finally { SetupDiDestroyDeviceInfoList(list); }
        }

        private static string ReadInstanceId(IntPtr list, ref DeviceInfo info)
        {
            var id = new StringBuilder(512);
            if (!SetupDiGetDeviceInstanceIdW(list, ref info, id, (uint)id.Capacity, out uint needed))
            {
                int error = Marshal.GetLastWin32Error();
                if (error != ERROR_INSUFFICIENT_BUFFER || needed == 0 || needed > 32768) throw new Win32Exception(error);
                id = new StringBuilder((int)needed);
                if (!SetupDiGetDeviceInstanceIdW(list, ref info, id, (uint)id.Capacity, out needed))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            return id.ToString();
        }

        internal static bool IsBluetoothRadioInstanceId(string instanceId)
        {
            return !string.IsNullOrWhiteSpace(instanceId) &&
                (instanceId.StartsWith("USB\\", StringComparison.OrdinalIgnoreCase) ||
                 instanceId.StartsWith("PCI\\", StringComparison.OrdinalIgnoreCase) ||
                 instanceId.StartsWith("ACPI\\", StringComparison.OrdinalIgnoreCase));
        }

        // Fresh present Bluetooth class only; identical device properties to Get-PnpDeviceProperty.
        internal static GlowStartupData.PropertyRow[] ReadBluetoothRadios(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            Guid cls = BluetoothClass;
            IntPtr list = SetupDiGetClassDevsW(ref cls, null, IntPtr.Zero, DIGCF_PRESENT);
            if (list == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error());
            try
            {
                var rows = new List<GlowStartupData.PropertyRow>();
                var identities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var buffer = new byte[4096];
                for (uint index = 0; ; index++)
                {
                    token.ThrowIfCancellationRequested();
                    var info = new DeviceInfo { Size = (uint)Marshal.SizeOf(typeof(DeviceInfo)) };
                    if (!SetupDiEnumDeviceInfo(list, index, ref info))
                    {
                        int error = Marshal.GetLastWin32Error();
                        if (error != ERROR_NO_MORE_ITEMS) throw new Win32Exception(error);
                        break;
                    }
                    string identity = ReadInstanceId(list, ref info);
                    if (!IsBluetoothRadioInstanceId(identity) || !identities.Add(identity)) continue;
                    object name = ReadBluetoothProperty(list, ref info, DeviceProperties, 14, buffer);
                    if (string.IsNullOrWhiteSpace(name as string))
                        name = ReadBluetoothProperty(list, ref info, DeviceProperties, 2, buffer);
                    var values = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
                    {
                        ["DeviceID"] = identity,
                        ["FriendlyName"] = name,
                        ["Manufacturer"] = ReadBluetoothProperty(list, ref info, DeviceProperties, 13, buffer),
                        ["LmpVersion"] = ReadBluetoothProperty(list, ref info, BluetoothRadioProperties, 4, buffer),
                        ["DriverVersion"] = ReadBluetoothProperty(list, ref info, DriverProperties, 3, buffer),
                        ["DriverDate"] = ReadBluetoothProperty(list, ref info, DriverProperties, 2, buffer),
                        ["HardwareID"] = ReadBluetoothProperty(list, ref info, DeviceProperties, 3, buffer)
                    };
                    rows.Add(new GlowStartupData.PropertyRow(values));
                }
                return rows.ToArray();
            }
            finally { SetupDiDestroyDeviceInfoList(list); }
        }

        private static object ReadBluetoothProperty(IntPtr list, ref DeviceInfo info, Guid format, uint property, byte[] buffer)
        {
            // An individual unavailable property must not discard the other fields/radios.
            try { return ReadProperty(list, ref info, format, property, buffer); }
            catch (Win32Exception) { return null; }
        }
        private static object ReadProperty(IntPtr list, ref DeviceInfo info, Guid format, uint property, byte[] buffer)
        {
            var key = new PropertyKey(format, property);
            if (!SetupDiGetDevicePropertyW(list, ref info, ref key, out uint type, buffer, (uint)buffer.Length, out uint needed, 0))
            {
                int error = Marshal.GetLastWin32Error();
                if (error == 1168) return null; // ERROR_NOT_FOUND: absent property
                if (error != ERROR_INSUFFICIENT_BUFFER || needed == 0 || needed > 65536) throw new Win32Exception(error);
                buffer = new byte[needed];
                if (!SetupDiGetDevicePropertyW(list, ref info, ref key, out type, buffer, (uint)buffer.Length, out needed, 0))
                {
                    int retryError = Marshal.GetLastWin32Error();
                    if (retryError == 1168) return null;
                    throw new Win32Exception(retryError);
                }
            }
            if (needed == 0 || needed > buffer.Length) return null;
            switch (type)
            {
                case 0x03: // DEVPROP_TYPE_BYTE
                    return needed == 1 ? (object)buffer[0] : null;
                case 0x12: // DEVPROP_TYPE_STRING
                    return needed % 2 == 0 ? Encoding.Unicode.GetString(buffer, 0, (int)needed).TrimEnd('\0').Trim() : null;
                case 0x2012: // DEVPROP_TYPE_STRING_LIST
                    return needed % 2 == 0 ? Encoding.Unicode.GetString(buffer, 0, (int)needed)
                        .Split(new[] { '\0' }, StringSplitOptions.RemoveEmptyEntries) : null;
                case 0x0D: // DEVPROP_TYPE_GUID
                    if (needed != 16) return null;
                    var guidBytes = new byte[16];
                    Buffer.BlockCopy(buffer, 0, guidBytes, 0, guidBytes.Length);
                    Guid guid = new Guid(guidBytes);
                    return guid == Guid.Empty ? null : guid.ToString("B");
                case 0x10: // DEVPROP_TYPE_FILETIME; INF dates are calendar dates.
                    if (needed != 8) return null;
                    try
                    {
                        DateTime date = DateTime.SpecifyKind(DateTime.FromFileTimeUtc(BitConverter.ToInt64(buffer, 0)).Date, DateTimeKind.Unspecified);
                        return ManagementDateTimeConverter.ToDmtfDateTime(date);
                    }
                    catch (ArgumentException) { return null; }
                default: return null;
            }
        }
    }
}