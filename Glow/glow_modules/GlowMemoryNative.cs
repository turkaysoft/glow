using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Glow
{
    // SMBIOS Type 17 Form Factor is not the CIM Win32_PhysicalMemory.FormFactor enum.
    internal static class GlowMemoryNative
    {
        internal sealed class MemoryDevice
        {
            internal string Locator, Bank, Serial;
            internal ulong Capacity;
            internal byte FormFactor;
        }
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint GetSystemFirmwareTable(uint provider, uint tableId, [Out] byte[] buffer, uint size);

        internal static MemoryDevice[] Read()
        {
            try
            {
                const uint rsmb = 0x52534D42; // 'RSMB'
                uint size = GetSystemFirmwareTable(rsmb, 0, null, 0);
                if (size < 8 || size > 16 * 1024 * 1024) return new MemoryDevice[0];
                var buffer = new byte[size];
                uint written = GetSystemFirmwareTable(rsmb, 0, buffer, size);
                if (written != size) return new MemoryDevice[0];
                return ParseRawTable(buffer);
            }
            catch { return new MemoryDevice[0]; }
        }

        internal static MemoryDevice[] ParseRawTable(byte[] buffer)
        {
            var empty = new MemoryDevice[0];
            if (buffer == null || buffer.Length < 8 || buffer.Length > 16 * 1024 * 1024) return empty;
            uint tableLength = BitConverter.ToUInt32(buffer, 4);
            if (tableLength == 0 || tableLength > buffer.Length - 8) return empty;
            int end = 8 + (int)tableLength, position = 8;
            var result = new List<MemoryDevice>();
            while (position <= end - 4)
            {
                byte type = buffer[position], length = buffer[position + 1];
                if (length < 4 || position + length > end) return empty;
                int stringStart = position + length, stringEnd = stringStart;
                while (stringEnd + 1 < end && (buffer[stringEnd] != 0 || buffer[stringEnd + 1] != 0)) stringEnd++;
                if (stringEnd + 1 >= end) return empty;
                if (type == 127) return result.ToArray();
                if (type == 17 && length >= 0x15)
                {
                    var strings = new List<string>();
                    int begin = stringStart;
                    for (int i = stringStart; i <= stringEnd; i++)
                    {
                        if (buffer[i] != 0) continue;
                        if (i == begin) break;
                        strings.Add(Encoding.UTF8.GetString(buffer, begin, i - begin).Trim());
                        begin = i + 1;
                    }
                    string Field(int offset)
                    {
                        if (offset >= length) return string.Empty;
                        int index = buffer[position + offset];
                        return index > 0 && index <= strings.Count ? strings[index - 1] : string.Empty;
                    }
                    ushort size = BitConverter.ToUInt16(buffer, position + 0x0c);
                    ulong capacity = 0;
                    if (size == 0x7fff && length >= 0x20)
                        capacity = (BitConverter.ToUInt32(buffer, position + 0x1c) & 0x7fffffffU) * 1048576UL;
                    else if (size != 0 && size != 0xffff && size != 0x7fff)
                        capacity = (ulong)(size & 0x7fff) * ((size & 0x8000) != 0 ? 1024UL : 1048576UL);
                    if (capacity != 0)
                    {
                        if (result.Count >= 4096) return empty;
                        result.Add(new MemoryDevice
                        {
                            Locator = Field(0x10),
                            Bank = Field(0x11),
                            Serial = Field(0x18),
                            Capacity = capacity,
                            FormFactor = buffer[position + 0x0e]
                        });
                    }
                }
                position = stringEnd + 2;
            }
            return empty;
        }

        internal static MemoryDevice FindMatchingDevice(MemoryDevice[] devices, string locator, string bank, string serial, ulong capacity)
        {
            bool Same(string a, string b) => !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) &&
                string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
            bool Known(string s) => !string.IsNullOrWhiteSpace(s) && s.Any(c => c != '0' && !char.IsWhiteSpace(c))
                && !s.Equals("Unknown", StringComparison.OrdinalIgnoreCase);
            if (devices == null || capacity == 0 || string.IsNullOrWhiteSpace(locator)) return null;
            var matches = devices.Where(row => row.Capacity == capacity && Same(locator, row.Locator) &&
                (string.IsNullOrWhiteSpace(bank) || string.IsNullOrWhiteSpace(row.Bank) || Same(bank, row.Bank)) &&
                (!Known(serial) || !Known(row.Serial) || Same(serial, row.Serial))).ToArray();
            return matches.Length == 1 ? matches[0] : null;
        }

        internal static string ExtendedFormFactor(MemoryDevice[] devices, string locator, string bank, string serial, ulong capacity)
        {
            var row = FindMatchingDevice(devices, locator, bank, serial, capacity);
            if (row == null || row.FormFactor < 0x10) return null; // retain the detailed existing CIM map for old devices
            switch (row.FormFactor)
            {
                case 0x10: return "DIE";
                case 0x11: return "CAMM";
                case 0x12: return "CUDIMM";
                case 0x13: return "CSODIMM";
                default: return "UNKNOWN";
            }
        }
    }
}
