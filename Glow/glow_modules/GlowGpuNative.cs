using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Glow
{
    // Native Windows graphics API; no child processes, XML or third-party dependencies.
    internal static class GlowGpuNative
    {
        internal sealed class AdapterInfo
        {
            internal string Name;
            internal string DeviceInstanceId;
            internal uint VendorId, DeviceId, SubSysId, Revision;
            internal ulong Luid, DedicatedVideoMemory, SharedSystemMemory;
            internal int[] FeatureLevels = new int[0];
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Luid
        {
            internal uint LowPart;
            internal int HighPart;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct AdapterDesc1
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            internal string Description;
            internal uint VendorId, DeviceId, SubSysId, Revision;
            internal UIntPtr DedicatedVideoMemory, DedicatedSystemMemory, SharedSystemMemory;
            internal Luid AdapterLuid;
            internal uint Flags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DisplayConfigHeader
        {
            internal uint Type, Size;
            internal Luid AdapterId;
            internal uint Id;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DisplayConfigAdapterName
        {
            internal DisplayConfigHeader Header;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            internal string AdapterDevicePath;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DeviceInterfaceData
        {
            internal uint Size;
            internal Guid InterfaceClassGuid;
            internal uint Flags;
            internal UIntPtr Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DeviceInfoData
        {
            internal uint Size;
            internal Guid ClassGuid;
            internal uint DevInst;
            internal UIntPtr Reserved;
        }

        private const int DxgiErrorNotFound = unchecked((int)0x887A0002);
        private const uint SoftwareAdapter = 2;
        private static readonly Guid Factory1Id = new Guid("770AAE78-F26F-4DBA-A829-253C83D1B387");
        private static readonly Guid D3D12DeviceId = new Guid("189819F1-1DB6-4B57-BE54-1821339B85F7");
        private static readonly int[] FeatureLevels11 = { 0xC100, 0xC000, 0xB100, 0xB000, 0xA100, 0xA000, 0x9300, 0x9200, 0x9100 };
        private static readonly int[] FeatureLevels12 = { 0xC200, 0xC100, 0xC000, 0xB100, 0xB000 };

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("dxgi.dll", ExactSpelling = true)]
        private static extern int CreateDXGIFactory1(ref Guid riid, out IntPtr factory);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int EnumAdapters1Delegate(IntPtr self, uint index, out IntPtr adapter);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetDesc1Delegate(IntPtr self, out AdapterDesc1 desc);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("d3d11.dll", ExactSpelling = true)]
        private static extern int D3D11CreateDevice(IntPtr adapter, uint driverType, IntPtr software, uint flags,
            [In] int[] featureLevels, uint featureLevelCount, uint sdkVersion, IntPtr device,
            out int featureLevel, IntPtr immediateContext);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("d3d12.dll", ExactSpelling = true)]
        private static extern int D3D12CreateDevice(IntPtr adapter, int minimumFeatureLevel, ref Guid riid, IntPtr device);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern int DisplayConfigGetDeviceInfo(ref DisplayConfigAdapterName requestPacket);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("setupapi.dll", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr SetupDiCreateDeviceInfoList(IntPtr classGuid, IntPtr parent);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiOpenDeviceInterfaceW(IntPtr set, string path, uint flags, ref DeviceInterfaceData data);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiGetDeviceInterfaceDetailW(IntPtr set, ref DeviceInterfaceData data,
            IntPtr detail, uint detailSize, out uint required, ref DeviceInfoData info);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiGetDeviceInstanceIdW(IntPtr set, ref DeviceInfoData info,
            StringBuilder instanceId, uint size, out uint required);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

        [DllImport("setupapi.dll", ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);

        private static T VtableMethod<T>(IntPtr instance, int slot) where T : class
        {
            return (T)(object)Marshal.GetDelegateForFunctionPointer(
                Marshal.ReadIntPtr(Marshal.ReadIntPtr(instance), slot * IntPtr.Size), typeof(T));
        }

        internal static AdapterInfo[] Query(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var cards = new List<AdapterInfo>();
            Guid iid = Factory1Id;
            IntPtr factory;
            int hr = CreateDXGIFactory1(ref iid, out factory);
            if (hr < 0 || factory == IntPtr.Zero)
            {
                if (factory != IntPtr.Zero) Marshal.Release(factory);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                return cards.ToArray();
            }
            try
            {
                // IDXGIFactory1::EnumAdapters1 is slot 12 after IUnknown/IDXGIObject/IDXGIFactory.
                var enumerate = VtableMethod<EnumAdapters1Delegate>(factory, 12);
                for (uint i = 0; i < 256; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    IntPtr adapter;
                    hr = enumerate(factory, i, out adapter);
                    if (hr < 0 || adapter == IntPtr.Zero)
                    {
                        if (adapter != IntPtr.Zero) Marshal.Release(adapter);
                        if (hr != DxgiErrorNotFound && hr < 0) Marshal.ThrowExceptionForHR(hr);
                        break;
                    }
                    try
                    {
                        // IDXGIAdapter1::GetDesc1 follows IDXGIAdapter::CheckInterfaceSupport.
                        var getDesc = VtableMethod<GetDesc1Delegate>(adapter, 10);
                        if (getDesc(adapter, out AdapterDesc1 desc) < 0 || (desc.Flags & SoftwareAdapter) != 0)
                            continue;
                        cancellationToken.ThrowIfCancellationRequested();
                        var card = new AdapterInfo
                        {
                            Name = (desc.Description ?? string.Empty).Trim(),
                            DeviceInstanceId = GetInstanceId(desc.AdapterLuid),
                            VendorId = desc.VendorId,
                            DeviceId = desc.DeviceId,
                            SubSysId = desc.SubSysId,
                            Revision = desc.Revision,
                            Luid = ((ulong)(uint)desc.AdapterLuid.HighPart << 32) | desc.AdapterLuid.LowPart,
                            DedicatedVideoMemory = desc.DedicatedVideoMemory.ToUInt64(),
                            SharedSystemMemory = desc.SharedSystemMemory.ToUInt64(),
                            FeatureLevels = QueryFeatureLevels(adapter, cancellationToken)
                        };
                        cards.Add(card);
                    }
                    finally { Marshal.Release(adapter); }
                }
            }
            finally { Marshal.Release(factory); }
            return cards.ToArray();
        }

        private static int[] QueryFeatureLevels(IntPtr adapter, CancellationToken cancellationToken)
        {
            var supported = new HashSet<int>();
            int max11 = 0;
            try
            {
                // DriverType UNKNOWN is mandatory when an explicit adapter is supplied.
                // Null device and context outputs query capability without creating a rendering device.
                int hr = D3D11CreateDevice(adapter, 0, IntPtr.Zero, 0, FeatureLevels11,
                    (uint)FeatureLevels11.Length, 7, IntPtr.Zero, out int level, IntPtr.Zero);
                if (hr >= 0 && Array.IndexOf(FeatureLevels11, level) >= 0)
                {
                    max11 = level;
                    foreach (int item in FeatureLevels11)
                        if (item <= level) supported.Add(item);
                }
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }

            // 12.2 is not exposed by D3D11. Use the documented null-output
            // D3D12 capability check (S_FALSE is success); stop at highest level.
            try
            {
                Guid iid = D3D12DeviceId;
                foreach (int level in FeatureLevels12)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (max11 != 0 && level <= max11) break;
                    if (D3D12CreateDevice(adapter, level, ref iid, IntPtr.Zero) < 0) continue;
                    foreach (int item in FeatureLevels12)
                        if (item <= level) supported.Add(item);
                    break;
                }
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
            return supported.OrderByDescending(x => x).ToArray();
        }

        private static string GetInstanceId(Luid luid)
        {
            var request = new DisplayConfigAdapterName
            {
                Header = new DisplayConfigHeader
                {
                    Type = 4, // DISPLAYCONFIG_DEVICE_INFO_GET_ADAPTER_NAME
                    Size = (uint)Marshal.SizeOf(typeof(DisplayConfigAdapterName)),
                    AdapterId = luid
                },
                AdapterDevicePath = string.Empty
            };
            if (DisplayConfigGetDeviceInfo(ref request) != 0 || string.IsNullOrWhiteSpace(request.AdapterDevicePath))
                return string.Empty;
            IntPtr set = SetupDiCreateDeviceInfoList(IntPtr.Zero, IntPtr.Zero);
            if (set == IntPtr.Zero || set == new IntPtr(-1)) return string.Empty;
            try
            {
                var iface = new DeviceInterfaceData { Size = (uint)Marshal.SizeOf(typeof(DeviceInterfaceData)) };
                var info = new DeviceInfoData { Size = (uint)Marshal.SizeOf(typeof(DeviceInfoData)) };
                if (!SetupDiOpenDeviceInterfaceW(set, request.AdapterDevicePath, 0, ref iface)) return string.Empty;
                SetupDiGetDeviceInterfaceDetailW(set, ref iface, IntPtr.Zero, 0, out uint required, ref info);
                if (required < 8 || required > 65536) return string.Empty;
                IntPtr buffer = Marshal.AllocHGlobal((int)required);
                try
                {
                    // SP_DEVICE_INTERFACE_DETAIL_DATA_W has cbSize 8 on 64-bit Windows.
                    Marshal.WriteInt32(buffer, IntPtr.Size == 8 ? 8 : 6);
                    info.Size = (uint)Marshal.SizeOf(typeof(DeviceInfoData));
                    if (!SetupDiGetDeviceInterfaceDetailW(set, ref iface, buffer, required, out _, ref info))
                        return string.Empty;
                    var instance = new StringBuilder(4096);
                    return SetupDiGetDeviceInstanceIdW(set, ref info, instance, (uint)instance.Capacity, out _)
                        ? instance.ToString().Trim() : string.Empty;
                }
                finally { Marshal.FreeHGlobal(buffer); }
            }
            finally { SetupDiDestroyDeviceInfoList(set); }
        }

        private static string NativePciSignature(AdapterInfo card)
        {
            if (card.VendorId == 0 || card.VendorId > 0xFFFF || card.DeviceId == 0 || card.DeviceId > 0xFFFF || card.Revision > 0xFF)
                return null;
            return string.Format(CultureInfo.InvariantCulture, "{0:X4}:{1:X4}:{2:X8}:{3:X2}",
                card.VendorId, card.DeviceId, card.SubSysId, card.Revision);
        }

        private static string WmiPciSignature(string instanceId)
        {
            if (string.IsNullOrWhiteSpace(instanceId)) return null;
            string[] sections = instanceId.Trim().Split('\\');
            if (sections.Length < 3 || !sections[0].Equals("PCI", StringComparison.OrdinalIgnoreCase)) return null;
            string[] parts = sections[1].Split('&');
            var required = new[] { "VEN_", "DEV_", "SUBSYS_", "REV_" };
            var lengths = new[] { 4, 4, 8, 2 };
            var values = new uint[4];
            for (int i = 0; i < required.Length; i++)
            {
                string prefix = required[i];
                string[] matches = parts.Where(p => p.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToArray();
                if (matches.Length != 1 || matches[0].Length != prefix.Length + lengths[i] ||
                    !uint.TryParse(matches[0].Substring(prefix.Length), NumberStyles.AllowHexSpecifier,
                        CultureInfo.InvariantCulture, out values[i])) return null;
            }
            if (values[0] == 0 || values[1] == 0) return null;
            return string.Format(CultureInfo.InvariantCulture, "{0:X4}:{1:X4}:{2:X8}:{3:X2}",
                values[0], values[1], values[2], values[3]);
        }

        internal static AdapterInfo[] MatchAdapters(string[] instanceIds, AdapterInfo[] cards)
        {
            if (instanceIds == null) throw new ArgumentNullException(nameof(instanceIds));
            if (cards == null) throw new ArgumentNullException(nameof(cards));
            var result = new AdapterInfo[instanceIds.Length];
            var used = new HashSet<AdapterInfo>();
            var ids = instanceIds.Select(s => (s ?? string.Empty).Trim()).ToArray();
            // Match actual PnP device instance identity before using PCI model identifiers.
            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                if (id.Length == 0 || ids.Count(s => string.Equals(s, id, StringComparison.OrdinalIgnoreCase)) != 1) continue;
                var exact = cards.Where(c => c != null && !used.Contains(c) &&
                    string.Equals(c.DeviceInstanceId, id, StringComparison.OrdinalIgnoreCase)).ToArray();
                if (exact.Length == 1)
                {
                    result[i] = exact[0];
                    used.Add(exact[0]);
                }
            }
            var signatures = ids.Select(WmiPciSignature).ToArray();
            // If the native instance could not be retrieved (e.g. headless GPU),
            // only match a complete, unambiguous PCI signature; never guess by name.
            for (int i = 0; i < ids.Length; i++)
            {
                string key = signatures[i];
                if (result[i] != null || key == null || Enumerable.Range(0, signatures.Length).Count(j => result[j] == null && signatures[j] == key) != 1) continue;
                var sameModel = cards.Where(c => c != null && !used.Contains(c) && NativePciSignature(c) == key).ToArray();
                if (sameModel.Length != 1 || used.Contains(sameModel[0]) ||
                    !string.IsNullOrWhiteSpace(sameModel[0].DeviceInstanceId)) continue;
                result[i] = sameModel[0];
                used.Add(sameModel[0]);
            }
            return result;
        }

        internal static string FormatFeatureLevel(int level)
        {
            return (level >> 12).ToString(CultureInfo.InvariantCulture) + "." +
                ((level >> 8) & 0xF).ToString(CultureInfo.InvariantCulture);
        }
    }
}