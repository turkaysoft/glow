using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using static Glow.TSModules;

namespace Glow
{
    internal static class GlowStartupData
    {
        internal sealed class PropertyRow
        {
            private readonly Dictionary<string, object> values;
            internal PropertyRow(Dictionary<string, object> values) { this.values = values; }
            internal object this[string key] => values.TryGetValue(key, out object value) ? value : null;
            internal string Text(string key) => Convert.ToString(this[key], CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
        }

        internal static PropertyRow[] ReadSnapshot(string ns, string query, string[] fields, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var rows = new List<PropertyRow>();
            try
            {
                var options = new EnumerationOptions { ReturnImmediately = true, Rewindable = false, DirectRead = true, Timeout = TimeSpan.FromSeconds(10) };
                using (var searcher = new ManagementObjectSearcher(ns, query, options))
                using (var results = searcher.Get())
                {
                    foreach (ManagementObject item in results.Cast<ManagementObject>())
                    {
                        using (item)
                        {
                            token.ThrowIfCancellationRequested();
                            var record = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                            foreach (string field in fields)
                            {
                                try
                                {
                                    object value = item[field];
                                    record[field] = value is Array array ? array.Clone() : value;
                                }
                                catch { record[field] = null; }
                            }
                            rows.Add(new PropertyRow(record));
                        }
                    }
                }
                return rows.ToArray();
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) TSErrorLog.LogException(ex, "GlowStartupData.ReadSnapshot()");
                return new PropertyRow[0];
            }
        }


        // One snapshot supplies the four Windows licensing labels; no raw product key is selected.
        internal static PropertyRow[] ReadWindowsLicense(CancellationToken token)
        {
            string[] fields = { "ID", "Name", "Description", "ProductKeyChannel", "LicenseStatus",
                "GracePeriodRemaining", "UseLicenseURL", "ValidationURL" };
            return ReadSnapshot(@"root\CIMV2",
                "SELECT " + string.Join(", ", fields) + " FROM SoftwareLicensingProduct WHERE PartialProductKey IS NOT NULL AND ApplicationID='55c92734-d682-4d71-983e-d6ec3f16059f' AND LicenseIsAddon=False", fields, token);
        }

        internal static PropertyRow SelectWindowsLicense(PropertyRow[] rows)
        {
            var candidates = (rows ?? new PropertyRow[0]).Where(r => r != null &&
                r.Text("Name").IndexOf("Windows", StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
            var active = candidates.Where(r => r.Text("LicenseStatus") == "1").ToArray();
            if (active.Length == 1) return active[0];
            if (active.Length > 1) return null;
            return candidates.Length == 1 ? candidates[0] : null;
        }

        internal static string NormalizeLicenseHost(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !Uri.TryCreate(value.Trim(), UriKind.Absolute, out Uri uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) || string.IsNullOrEmpty(uri.Host))
                return string.Empty;
            string host = uri.Host.TrimEnd('.');
            return host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? host.Substring(4) : host;
        }


        internal static string ReadKmsHost(PropertyRow license, CancellationToken token)
        {
            if (license == null || !Guid.TryParse(license.Text("ID"), out Guid id)) return string.Empty;
            string[] fields = { "KeyManagementServiceMachine", "DiscoveredKeyManagementServiceMachineName" };
            var rows = ReadSnapshot(@"root\CIMV2", "SELECT " + string.Join(", ", fields) +
                " FROM SoftwareLicensingProduct WHERE ID='" + id.ToString("D") + "' AND LicenseStatus=1", fields, token);
            if (rows.Length != 1) return string.Empty;
            return SelectKmsHost(rows[0].Text("KeyManagementServiceMachine"), rows[0].Text("DiscoveredKeyManagementServiceMachineName"));
        }

        internal static string SelectKmsHost(string configured, string discovered)
        {
            string Normalize(string raw)
            {
                string value = (raw ?? string.Empty).Trim().TrimEnd('.');
                if (value.Length == 0 || value.Length > 253) return string.Empty;
                if (IPAddress.TryParse(value, out IPAddress address))
                    return address.ToString();
                return Uri.CheckHostName(value) == UriHostNameType.Dns ? value : string.Empty;
            }
            string host = Normalize(configured);
            return host.Length > 0 ? host : Normalize(discovered);
        }
        internal static PropertyRow ReadDeviceGuard(CancellationToken token)
        {
            string[] fields = { "VirtualizationBasedSecurityStatus", "SecurityServicesRunning", "AvailableSecurityProperties" };
            var rows = ReadSnapshot(@"root\Microsoft\Windows\DeviceGuard",
                "SELECT " + string.Join(", ", fields) + " FROM Win32_DeviceGuard", fields, token);
            return rows.Length == 1 ? rows[0] : null;
        }

        // VBS/HVCI runtime state; third result is DMA availability only, never runtime proof.
        internal static int[] DeviceGuardStates(PropertyRow row)
        {
            var states = new[] { -1, -1, -1 };
            if (row == null) return states;
            if (int.TryParse(row.Text("VirtualizationBasedSecurityStatus"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int vbs))
                states[0] = vbs == 2 ? 1 : vbs == 0 ? 0 : -1;
            int ContainsCode(object value, int code)
            {
                if (!(value is Array array)) return -1;
                bool match = false;
                foreach (object item in array)
                {
                    if (item == null || !int.TryParse(Convert.ToString(item, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
                        return -1;
                    if (n == code) match = true;
                }
                return match ? 1 : 0;
            }
            states[1] = ContainsCode(row["SecurityServicesRunning"], 2);
            states[2] = ContainsCode(row["AvailableSecurityProperties"], 3);
            return states;
        }

        // Runtime DMA protection being on proves an enabled IOMMU; DMA off does not prove firmware IOMMU disabled.
        // 1 active; 0 DMA policy off; 2 available, activity unverified; -1 unknown.
        internal static int ResolveIommuState(int dmaAvailable, bool? dmaPolicyActive)
        {
            if (dmaPolicyActive == true) return 1;
            if (dmaPolicyActive == false) return 0;
            return dmaAvailable == 1 ? 2 : -1;
        }
        internal static bool? BoolValue(object value)
        {
            if (value == null || value == DBNull.Value) return null;
            if (value is bool b) return b;
            if (bool.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out bool parsed)) return parsed;
            return null;
        }

        internal static string TpmSpecVersion(string value)
        {
            string version = (value ?? string.Empty).Split(',')[0].Trim();
            return Version.TryParse(version, out Version parsed) && parsed.Major > 0 ? version : string.Empty;
        }

        internal static int TpmState(bool? activated, bool? enabled, string specVersion)
        {
            if (activated == false || enabled == false) return 0;
            if (activated != true || enabled != true) return -1;
            string version = TpmSpecVersion(specVersion);
            return version.Length == 0 ? -1 : version == "2.0" ? 1 : 0;
        }
        internal static PropertyRow[] ReadPnpDrivers(CancellationToken token)
        {
            // A failed native enumeration falls back to the original authoritative query.
            try
            {
                var native = GlowPnpNative.Read(token);
                if (native.Length > 0) return native;
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                if (GlowMain.debug_status) TSErrorLog.LogException(ex, "GlowStartupData.ReadPnpDrivers()");
            }
            string[] fields = { "FriendlyName", "DeviceName", "Manufacturer", "DriverProviderName", "DriverVersion", "DriverDate",
                "InfName", "DeviceID", "HardWareID", "ClassGuid", "DeviceClass" };
            var present = new HashSet<string>(ReadSnapshot(@"root\CIMV2", "SELECT DeviceID FROM Win32_PnPEntity WHERE Present=True", new[] { "DeviceID" }, token).Select(r => r.Text("DeviceID")), StringComparer.OrdinalIgnoreCase);
            if (present.Count == 0) return new PropertyRow[0];
            return ReadSnapshot(@"root\CIMV2", "SELECT " + string.Join(", ", fields) + " FROM Win32_PnPSignedDriver", fields, token).Where(row => present.Contains(row.Text("DeviceID"))).ToArray();
        }



        internal static string FormatNetworkLinkSpeed(string value, string unknown)
        {
            if (!ulong.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out ulong bps) || bps == 0 ||
                bps == uint.MaxValue || bps > 1000000000000000UL) return unknown;
            decimal mbps = bps / 1000000m, mbpsBytes = mbps / 8m;
            string first = mbps >= 1000m ? string.Format("{0:0.##} Gbps", mbps / 1000m) : string.Format("{0:0.##} Mbps", mbps);
            string second = mbpsBytes >= 1000m ? string.Format("{0:0.##} GB/s", mbpsBytes / 1000m) : string.Format("{0:0.##} MB/s", mbpsBytes);
            return first + " - (" + second + ")";
        }

        internal static bool? BatteryPresence(int status)
        {
            if (status == 255 || status < 0) return null;
            return (status & 128) == 0;
        }
        // 0 unknown, 1 charging, 2 discharging, 3 stable, 4 full, 5 capacity unavailable.
        internal static int BatteryFlowState(bool ratesKnown, bool remainingKnown, bool percentKnown, float percent,
            decimal full, decimal remaining, decimal chargeNet, decimal dischargeNet, decimal threshold)
        {
            if (!ratesKnown || !remainingKnown || remaining < 0) return 0;
            if (dischargeNet >= threshold && remaining > 0) return 2;
            if (chargeNet >= threshold)
                return full <= 0 ? 5 : full > remaining ? 1 : percentKnown && percent >= 100 ? 4 : 0;
            if (!percentKnown || percent < 0 || percent > 100) return 0;
            if (percent >= 100 && (full <= 0 || remaining >= full)) return 4;
            return 3;
        }
        internal static string FirstHardwareId(object raw)
        {
            if (raw is string[] ids) return ids.FirstOrDefault(id => !string.IsNullOrWhiteSpace(id))?.Trim() ?? string.Empty;
            return Convert.ToString(raw)?.Trim() ?? string.Empty;
        }

        internal static int? SystemMemorySlots(CancellationToken token)
        {
            var rows = ReadSnapshot(@"root\CIMV2", "SELECT MemoryDevices FROM Win32_PhysicalMemoryArray WHERE Use=3", new[] { "MemoryDevices" }, token);
            if (rows.Length == 0) return null;
            int slots = 0;
            foreach (var row in rows)
            {
                if (!int.TryParse(row.Text("MemoryDevices"), out int count) || count <= 0 || count > 65535 || slots > int.MaxValue - count) return null;
                slots += count;
            }
            return slots;
        }
        internal static string MemoryTypeName(int smbiosType, int legacyType, string unknown, string other, string synchronous, string cache, string nonVolatile)
        {
            // SMBIOS Type 17 and Windows CIM MemoryType are distinct enumerations.
            var raw = new Dictionary<int, string> {
                { 3,"DRAM" },{ 4,"EDRAM" },{ 5,"VRAM" },{ 6,"SRAM" },{ 7,"RAM" },{ 8,"ROM" },
                { 9,"FLASH" },{ 10,"EEPROM" },{ 11,"FEPROM" },{ 12,"EPROM" },{ 13,"CDRAM" },
                { 14,"3DRAM" },{ 15,"SDRAM" },{ 16,"SGRAM" },{ 17,"RDRAM" },{ 18,"DDR" },
                { 19,"DDR2" },{ 20,"DDR2 FB-DIMM" },{ 24,"DDR3" },{ 25,"FBD2" },{ 26,"DDR4" },
                { 27,"LPDDR" },{ 28,"LPDDR2" },{ 29,"LPDDR3" },{ 30,"LPDDR4" },{ 31,nonVolatile },
                { 32,"HBM" },{ 33,"HBM2" },{ 34,"DDR5" },{ 35,"LPDDR5" },{ 36,"HBM3" },{ 37,"MRDIMM" }
            };
            if (raw.TryGetValue(smbiosType, out string name)) return name;
            if (smbiosType > 2) return unknown;
            var legacy = new Dictionary<int, string> {
                { 1,other },{ 2,"DRAM" },{ 3,synchronous },{ 4,cache },{ 5,"EDO" },{ 6,"EDRAM" },
                { 7,"VRAM" },{ 8,"SRAM" },{ 9,"RAM" },{ 10,"ROM" },{ 11,"FLASH" },{ 12,"EEPROM" },
                { 13,"FEPROM" },{ 14,"EPROM" },{ 15,"CDRAM" },{ 16,"3DRAM" },{ 17,"SDRAM" },{ 18,"SGRAM" },
                { 19,"RDRAM" },{ 20,"DDR" },{ 21,"DDR2" },{ 22,"DDR2 FB-DIMM" },{ 24,"DDR3" },
                { 25,"FBD2" },{ 26,"DDR4" }
            };
            if (legacy.TryGetValue(legacyType, out name)) return name;
            return smbiosType == 1 ? other : unknown;
        }

        internal static double? MemoryClockMHz(int smbiosType, int legacyType, double rate)
        {
            if (rate <= 0 || double.IsNaN(rate) || double.IsInfinity(rate)) return null;
            if (new[] { 18, 19, 20, 24, 26, 27, 28, 29, 30, 34, 35 }.Contains(smbiosType) ||
                (smbiosType <= 2 && new[] { 20, 21, 22, 24, 26, 27, 28, 29, 30, 34, 35 }.Contains(legacyType))) return rate / 2.0;
            if (smbiosType == 15 || smbiosType == 16 || (smbiosType <= 2 && (legacyType == 17 || legacyType == 18))) return rate;
            return null;
        }
        internal static string FormatCpuUsage(float? sample, string unknown)
        {
            return sample.HasValue && !float.IsNaN(sample.Value) && !float.IsInfinity(sample.Value) && sample.Value >= 0 && sample.Value <= 100
                ? sample.Value.ToString("F1", CultureInfo.CurrentCulture) + "%" : unknown;
        }
        internal static string NormalizeMonitorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return string.Empty;
            id = id.Trim();
            if (id.StartsWith(@"\\?\", StringComparison.Ordinal)) id = id.Substring(4);
            string[] parts = id.Replace('#', '\\').Split('\\');
            if (parts.Length < 2 || (!parts[0].Equals("DISPLAY", StringComparison.OrdinalIgnoreCase) && !parts[0].Equals("MONITOR", StringComparison.OrdinalIgnoreCase))) return string.Empty;
            string model = parts[1].Trim();
            if (model.Length == 0) return string.Empty;
            if (parts.Length < 3 || string.IsNullOrWhiteSpace(parts[2]) || parts[2][0] == '{') return "DISPLAY\\" + model;
            string instance = parts[2].Trim();
            int suffix = instance.LastIndexOf('_');
            if (suffix > 0 && suffix + 1 < instance.Length && instance.Substring(suffix + 1).All(char.IsDigit))
                instance = instance.Substring(0, suffix);
            return "DISPLAY\\" + model + "\\" + instance;
        }
        internal static int MatchMonitor(string deviceId, string[] instances)
        {
            string key = NormalizeMonitorId(deviceId);
            if (key.Length == 0) return -1;
            var matches = instances.Select((id, index) => new { Key = NormalizeMonitorId(id), Index = index })
                .Where(item => string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (matches.Length == 1) return matches[0].Index;
            if (matches.Length > 1 || key.Count(ch => ch == '\\') > 1) return -1;
            var byModel = instances.Select((id, index) => new { Key = NormalizeMonitorId(id), Index = index })
                .Where(item => item.Key.StartsWith(key + "\\", StringComparison.OrdinalIgnoreCase)).ToArray();
            return byModel.Length == 1 ? byModel[0].Index : -1;
        }

        internal static ulong? DiskBytes(object value)
        {
            return ulong.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.None, CultureInfo.InvariantCulture, out ulong bytes) ? (ulong?)bytes : null;
        }

        internal static bool TryDiskVolumeTotals(ulong? physical, IEnumerable<ulong?> sizes, IEnumerable<ulong?> free, out ulong usedBytes, out ulong freeBytes)
        {
            usedBytes = freeBytes = 0;
            var capacity = sizes.ToArray();
            var remaining = free.ToArray();
            if (capacity.Length == 0 || capacity.Length != remaining.Length) return false;
            ulong total = 0, available = 0;
            for (int i = 0; i < capacity.Length; i++)
            {
                if (!capacity[i].HasValue || capacity[i].Value == 0 || !remaining[i].HasValue || remaining[i].Value > capacity[i].Value) return false;
                if (ulong.MaxValue - total < capacity[i].Value || ulong.MaxValue - available < remaining[i].Value) return false;
                total += capacity[i].Value;
                available += remaining[i].Value;
            }
            if (physical.HasValue && total > physical.Value) return false;
            usedBytes = total - available;
            freeBytes = available;
            return true;
        }

        internal static int? DiskUsagePercent(ulong? capacity, ulong? used)
        {
            if (!capacity.HasValue || capacity.Value == 0 || !used.HasValue || used.Value > capacity.Value) return null;
            return (int)((decimal)used.Value * 100m / capacity.Value);
        }

        internal static PropertyRow[] ReadPhysicalDisks(CancellationToken token)
        {
            string[] fields = { "DeviceID", "MediaType", "SerialNumber", "FriendlyName" };
            return ReadSnapshot(@"root\Microsoft\Windows\Storage", "SELECT " + string.Join(", ", fields) + " FROM MSFT_PhysicalDisk", fields, token);
        }

        internal static PropertyRow MatchPhysicalDisk(PropertyRow[] rows, string serial, string model)
        {
            bool ValidSerial(string value) => !string.IsNullOrWhiteSpace(value) && value.Any(c => c != '0' && !char.IsWhiteSpace(c))
                && !string.Equals(value, "Unknown", StringComparison.OrdinalIgnoreCase);
            bool Same(string a, string b) => !string.IsNullOrWhiteSpace(a) && string.Equals(a.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
            if (ValidSerial(serial))
            {
                var matches = rows.Where(r => Same(serial, r.Text("SerialNumber"))).ToArray();
                if (matches.Length == 1) return matches[0];
                if (matches.Length > 1) return null;
            }
            var candidates = rows.Where(r => Same(model, r.Text("FriendlyName")) &&
                (!ValidSerial(serial) || !ValidSerial(r.Text("SerialNumber")))).ToArray();
            if (candidates.Length == 1) return candidates[0];
            return null;
        }

        internal static Dictionary<int, PropertyRow> ReadMsftDisks(CancellationToken token)
        {
            string[] fields = { "Number", "Model", "Manufacturer", "PartitionStyle", "BusType", "HealthStatus", "BootFromDisk", "IsBoot", "Size", "NumberOfPartitions" };
            var result = new Dictionary<int, PropertyRow>();
            foreach (var row in ReadSnapshot(@"root\Microsoft\Windows\Storage", "SELECT " + string.Join(", ", fields) + " FROM MSFT_Disk", fields, token))
            {
                if (int.TryParse(row.Text("Number"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) && !result.ContainsKey(number))
                    result.Add(number, row);
            }
            return result;
        }

        internal static Dictionary<int, PropertyRow> ReadNetworkConfigurations(CancellationToken token)
        {
            string[] fields = { "Index", "DHCPEnabled", "DHCPServer", "DHCPLeaseObtained", "DHCPLeaseExpires", "IPAddress", "IPSubnet" };
            var result = new Dictionary<int, PropertyRow>();
            foreach (var row in ReadSnapshot(@"root\CIMV2", "SELECT " + string.Join(", ", fields) + " FROM Win32_NetworkAdapterConfiguration", fields, token))
            {
                if (int.TryParse(row.Text("Index"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int index) && !result.ContainsKey(index))
                    result.Add(index, row);
            }
            return result;
        }

        // Glow requires elevation. In restricted/non-elevated executions these protected
        // providers return AccessDenied; never infer that encryption or TPM is disabled.
        internal static bool CanReadProtectedProviders()
        {
            try
            {
                using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
                    return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }

        internal static Dictionary<string, int[]> ReadBitLocker(CancellationToken token)
        {
            string[] fields = { "DriveLetter", "ProtectionStatus", "ConversionStatus", "EncryptionMethod" };
            var result = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
            token.ThrowIfCancellationRequested();
            if (!CanReadProtectedProviders()) return result;
            // The provider is queried once. Empty or failed snapshots are unknown; never retry per drive.
            foreach (var row in ReadSnapshot(@"root\CIMV2\Security\MicrosoftVolumeEncryption",
                "SELECT " + string.Join(", ", fields) + " FROM Win32_EncryptableVolume", fields, token))
            {
                string letter = row.Text("DriveLetter");
                if (letter.Length != 2 || letter[1] != ':') continue;
                var values = new int[3];
                for (int i = 0; i < values.Length; i++)
                {
                    if (!int.TryParse(row.Text(fields[i + 1]), NumberStyles.Integer, CultureInfo.InvariantCulture, out values[i])) values[i] = -1;
                }
                if (values[0] < 0 || values[0] > 1) values[0] = -1;
                if (values[1] < 0 || values[1] > 5) values[1] = -1;
                if (values[2] < 0 || values[2] > 7) values[2] = -1;
                if (result.TryGetValue(letter, out int[] previous))
                {
                    for (int i = 0; i < values.Length; i++) if (values[i] != previous[i]) previous[i] = -1;
                }
                else result.Add(letter, values);
            }
            return result;
        }

        // -1 unknown; -2 known, mixed; otherwise a consistent provider value.
        internal static int AggregateBitLocker(int[] values)
        {
            if (values == null || values.Length == 0 || values.Any(v => v < 0)) return -1;
            return values.All(v => v == values[0]) ? values[0] : -2;
        }

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetFirmwareType(out uint type);
        internal static uint FirmwareType()
        {
            try { return GetFirmwareType(out uint type) ? type : 0; }
            catch (EntryPointNotFoundException) { return 0; }
        }
    }
}