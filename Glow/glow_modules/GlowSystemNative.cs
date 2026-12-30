using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;

namespace Glow
{
    internal static class GlowSystemNative
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct PerformanceInfo
        {
            internal uint Size;
            internal UIntPtr CommitTotal, CommitLimit, CommitPeak, PhysicalTotal, PhysicalAvailable;
            internal UIntPtr SystemCache, KernelTotal, KernelPaged, KernelNonpaged, PageSize;
            internal uint HandleCount, ProcessCount, ThreadCount;
        }
        internal sealed class Telemetry
        {
            internal ulong TotalPhysical, FreePhysical, TotalVirtual, FreeVirtual;
            internal uint Processes, Threads, Handles;
        }
        internal sealed class PowerPlan
        {
            internal Guid Id;
            internal string Name;
            internal int ScreenAc = -1, ScreenDc = -1, SleepAc = -1, SleepDc = -1;
        }
        private static readonly Guid VideoGroup = new Guid("7516b95f-f776-4464-8c53-06167f40cc99");
        private static readonly Guid VideoIdle = new Guid("3c0bc021-c8a8-4e07-a973-6b14cbcb2b7e");
        private static readonly Guid SleepGroup = new Guid("238c9fa8-0aad-41ed-83f4-97be242c8f20");
        private static readonly Guid SleepIdle = new Guid("29f6c1db-86da-48c5-9fdb-f2b67b1f44da");

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("psapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetPerformanceInfo(ref PerformanceInfo info, uint size);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("powrprof.dll")]
        private static extern uint PowerGetActiveScheme(IntPtr user, out IntPtr scheme);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("powrprof.dll")]
        private static extern uint PowerReadFriendlyName(IntPtr root, ref Guid scheme, IntPtr subgroup, IntPtr setting, [Out] byte[] buffer, ref uint size);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("powrprof.dll")]
        private static extern uint PowerReadACValueIndex(IntPtr root, ref Guid scheme, ref Guid subgroup, ref Guid setting, out uint value);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("powrprof.dll")]
        private static extern uint PowerReadDCValueIndex(IntPtr root, ref Guid scheme, ref Guid subgroup, ref Guid setting, out uint value);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr ptr);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("iphlpapi.dll")] private static extern uint GetBestInterface(uint destination, out uint index);
        [StructLayout(LayoutKind.Sequential)]
        private struct SockaddrIn6
        {
            internal ushort Family, Port;
            internal uint Flow;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)] internal byte[] Address;
            internal uint Scope;
        }
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("iphlpapi.dll")] private static extern uint GetBestInterfaceEx(ref SockaddrIn6 destination, out uint index);

        internal static NetworkInterface ReadRoutedNetworkInterface()
        {
            try
            {
                // 1.1.1.1 is a byte-order invariant IPv4 destination. This performs only an OS route lookup.
                bool ipv6 = GetBestInterface(0x01010101, out uint index) != 0;
                if (ipv6)
                {
                    var destination = new SockaddrIn6 { Family = 23, Address = IPAddress.Parse("2606:4700:4700::1111").GetAddressBytes() };
                    if (GetBestInterfaceEx(ref destination, out index) != 0) return null;
                }
                foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.OperationalStatus != OperationalStatus.Up) continue;
                    try { var props = nic.GetIPProperties(); if ((ipv6 ? props.GetIPv6Properties()?.Index : props.GetIPv4Properties()?.Index) == (int)index) return nic; } catch { }
                }
            }
            catch { }
            return null;
        }
        // Optional Windows kernel DMA guard policy information class. The class is not a stable public SDK contract.
        // Fail closed on unsupported kernel revisions, NTSTATUS failure, unexpected size or non-BOOLEAN values.
        private const int SystemDmaGuardPolicyInformation = 202;
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("ntdll.dll", ExactSpelling = true)]
        private static extern int NtQuerySystemInformation(int informationClass, out byte value, uint bufferLength, out uint returnLength);
        internal static bool? DecodeDmaGuardPolicy(int status, uint length, byte value)
        {
            return status == 0 && length == 1 && value <= 1 ? (bool?)(value == 1) : null;
        }
        internal static bool? ReadKernelDmaGuardPolicy()
        {
            try
            {
                int status = NtQuerySystemInformation(SystemDmaGuardPolicyInformation, out byte value, 1, out uint length);
                return DecodeDmaGuardPolicy(status, length, value);
            }
            catch (DllNotFoundException) { return null; }
            catch (EntryPointNotFoundException) { return null; }
            catch (BadImageFormatException) { return null; }
        }
        internal static Telemetry ReadTelemetry()
        {
            var info = new PerformanceInfo { Size = (uint)Marshal.SizeOf(typeof(PerformanceInfo)) };
            if (!GetPerformanceInfo(ref info, info.Size)) return null;
            ulong page = info.PageSize.ToUInt64();
            ulong physical = info.PhysicalTotal.ToUInt64(), free = info.PhysicalAvailable.ToUInt64();
            ulong limit = info.CommitLimit.ToUInt64(), committed = info.CommitTotal.ToUInt64();
            if (page == 0 || physical == 0 || free > physical || limit == 0 || committed > limit) return null;
            try
            {
                return new Telemetry
                {
                    TotalPhysical = checked(physical * page),
                    FreePhysical = checked(free * page),
                    TotalVirtual = checked(limit * page),
                    FreeVirtual = checked((limit - committed) * page),
                    Processes = info.ProcessCount,
                    Threads = info.ThreadCount,
                    Handles = info.HandleCount
                };
            }
            catch (OverflowException) { return null; }
        }

        internal static PowerPlan ReadPowerPlan(bool readDc)
        {
            if (PowerGetActiveScheme(IntPtr.Zero, out IntPtr ptr) != 0 || ptr == IntPtr.Zero) return null;
            Guid scheme;
            try { scheme = (Guid)Marshal.PtrToStructure(ptr, typeof(Guid)); }
            finally { LocalFree(ptr); }
            if (scheme == Guid.Empty) return null;
            var plan = new PowerPlan { Id = scheme };
            uint size = 0;
            PowerReadFriendlyName(IntPtr.Zero, ref scheme, IntPtr.Zero, IntPtr.Zero, null, ref size);
            if (size > 0 && size <= 65536 && size % 2 == 0)
            {
                var buffer = new byte[size];
                if (PowerReadFriendlyName(IntPtr.Zero, ref scheme, IntPtr.Zero, IntPtr.Zero, buffer, ref size) == 0 && size <= buffer.Length && size % 2 == 0)
                    plan.Name = Encoding.Unicode.GetString(buffer, 0, (int)size).TrimEnd('\0');
            }
            plan.ScreenAc = ReadPowerValue(scheme, VideoGroup, VideoIdle, true);
            plan.SleepAc = ReadPowerValue(scheme, SleepGroup, SleepIdle, true);
            if (readDc)
            {
                plan.ScreenDc = ReadPowerValue(scheme, VideoGroup, VideoIdle, false);
                plan.SleepDc = ReadPowerValue(scheme, SleepGroup, SleepIdle, false);
            }
            return plan;
        }
        private static int ReadPowerValue(Guid scheme, Guid subgroup, Guid setting, bool ac)
        {
            uint value;
            uint error = ac ? PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref subgroup, ref setting, out value)
                : PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref subgroup, ref setting, out value);
            return error == 0 && value <= int.MaxValue ? (int)value : -1;
        }
    }
}