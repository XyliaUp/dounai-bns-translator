using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Bns.Memory;

public class MemoryEditor(int processId) : IMemoryReader, IMemoryWriter, IPatternFinder, IDisposable
{
    private const uint MemCommit = 0x1000;
    private const uint PageReadOnly = 0x02;
    private const uint PageReadWrite = 0x04;
    private const uint PageExecuteRead = 0x20;
    private const uint PageExecuteReadWrite = 0x40;

    private Process? _process;
    private bool _disposed;

    private Process Process
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            try
            {
                if (_process != null && !_process.HasExited) return _process;
            }
            catch
            {
                _process?.Dispose();
                _process = null;
            }

            return _process = Process.GetProcessById(processId) ?? throw new InvalidOperationException("Invalid process.");
        }
    }

    public bool HasExited
    {
        get
        {
            try
            {
                return Process.HasExited;
            }
            catch
            {
                return true;
            }
        }
    }

    #region IMemoryReader
    public nint GetAddressAtAddress(nint address, bool? is64bit = true)
    {
        if (address == 0) return 0;

        if (!is64bit.HasValue && IsWow64Process(Process.Handle, out bool isWow64))
        {
            is64bit = !isWow64;
        }

        if (is64bit != false)
        {
            byte[] buffer = GetByteArrayAtAddress(address, 8);
            return (nint)BitConverter.ToInt64(buffer, 0);
        }

        byte[] buffer32 = GetByteArrayAtAddress(address, 4);
        return (nint)BitConverter.ToUInt32(buffer32, 0);
    }

    public byte[] GetByteArrayAtAddress(nint address, int bufferSize)
    {
        if (bufferSize <= 0) return [];
        byte[] array = new byte[bufferSize];
        if (address == 0) return array;

        if (!ReadProcessMemory(Process.Handle, address, array, (nuint)array.Length, out _))
        {
            int code = Marshal.GetLastWin32Error();
            if (code == 6) // ERROR_INVALID_HANDLE
            {
                _process?.Dispose();
                _process = null;
                ReadProcessMemory(Process.Handle, address, array, (nuint)array.Length, out _);
            }
        }
        return array;
    }

    public T GetAtAddress<T>(nint address) where T : struct
    {
        int size = Unsafe.SizeOf<T>();
        byte[] buffer = GetByteArrayAtAddress(address, size);
        return Unsafe.ReadUnaligned<T>(ref buffer[0]);
    }

    public string GetStringAtAddress(nint address, Encoding? encoding = null, int bufferSize = 256)
    {
        if (address == 0 || bufferSize <= 0) return string.Empty;

        encoding ??= Encoding.Unicode;
        byte[] array = GetByteArrayAtAddress(address, bufferSize);
        string text = encoding.GetString(array);
        int nullIndex = text.IndexOf('\0');
        return nullIndex >= 0 ? text[..nullIndex] : text;
    }

    public string GetStringValueAtAddress(nint address, Encoding? encoding = null, int bufferSize = 256, bool is64 = true)
    {
        nint ptr = GetAddressAtAddress(address, is64);
        return GetStringAtAddress(ptr, encoding ?? Encoding.Unicode, bufferSize);
    }
    #endregion

    #region IMemoryWriter
    public void ReplaceAtAddress(nint address, string replacementBuffer, int offset = 0)
    {
        ReplaceAtAddress(address, replacementBuffer.HexStringToByteArray(), offset);
    }

    public void ReplaceAtAddress(nint address, byte[] replacementBuffer, int offset = 0)
    {
        address += offset;
        WriteProcessMemory(Process.Handle, address, replacementBuffer, (nuint)replacementBuffer.Length, out _);
    }

    public void ReplaceAtAddressSecure(nint address, string expectedBuffer, string replacementBuffer, int offset = 0)
    {
        ReplaceAtAddressSecure(address, expectedBuffer.HexStringToByteArray(), replacementBuffer.HexStringToByteArray(), offset);
    }

    public void ReplaceAtAddressSecure(nint address, byte[] expectedBuffer, byte[] replacementBuffer, int offset = 0)
    {
        address += offset;
        ArgumentOutOfRangeException.ThrowIfNotEqual(expectedBuffer.Length, replacementBuffer.Length);

        byte[] actual = GetByteArrayAtAddress(address, expectedBuffer.Length);
        if (ByteArrayCompare(expectedBuffer, actual) == 0)
        {
            ReplaceAtAddress(address, replacementBuffer);
            return;
        }

        throw new InvalidOperationException("Expected buffer not found at address.");
    }

    public void ReplaceStringAtAddress(nint address, string text, Encoding encoding, int offset = 0)
    {
        if (!text.EndsWith('\0'))
        {
            text += '\0';
        }
        byte[] bytes = encoding.GetBytes(text);
        ReplaceAtAddress(address, bytes, offset);
    }

    public static int ByteArrayCompare(byte[] b1, byte[] b2)
    {
        ArgumentNullException.ThrowIfNull(b1);
        ArgumentNullException.ThrowIfNull(b2);
        if (b1.Length != b2.Length) return b1.Length - b2.Length;

        int i = 0;
        while (i < b1.Length / 8)
        {
            ulong val1 = BitConverter.ToUInt64(b1, i * 8);
            ulong val2 = BitConverter.ToUInt64(b2, i * 8);

            if (val1 != val2)
            {
                for (int j = 0; j < 8; j++)
                {
                    int pos = i * 8 + j;
                    int diff = b1[pos] - b2[pos];
                    if (diff != 0) return diff;
                }
            }
            i++;
        }

        int remaining = b1.Length - (i * 8);
        for (int j = 0; j < remaining; j++)
        {
            int pos = i * 8 + j;
            int diff = b1[pos] - b2[pos];
            if (diff != 0) return diff;
        }

        return 0;
    }
    #endregion

    #region IPatternFinder
    public nint GetAddressForString(string text, Encoding encoding, nint minAddr = 0, nint maxAddr = 0)
    {
        byte[] bytes = encoding.GetBytes(text);
        return GetAddressForPattern(bytes, minAddr, maxAddr);
    }

    public List<nint> GetAddressesForString(string text, Encoding encoding, nint minAddr = 0, nint maxAddr = 0)
    {
        byte[] bytes = encoding.GetBytes(text);
        return GetAddressesForPattern(bytes, minAddr, maxAddr);
    }

    public nint GetAddressForPattern(string pattern, nint minAddr = 0, nint maxAddr = 0)
    {
        return GetAddressForPattern(pattern.HexStringToByteArray(), minAddr, maxAddr);
    }

    public nint GetAddressForPatternWithWildcards(string pattern, nint minAddr = 0, nint maxAddr = 0)
    {
        byte?[] compiled = ConvertWildcardPattern(pattern);
        if (compiled.Length == 0) return 0;

        GetSystemInfo(out SYSTEM_INFO sysInfo);
        long current = Math.Max((long)sysInfo.MinimumApplicationAddress, (long)minAddr);
        long limit = maxAddr > 0
            ? Math.Min((long)sysInfo.MaximumApplicationAddress, (long)maxAddr)
            : (long)sysInfo.MaximumApplicationAddress;
        nuint mbiSize = (nuint)Marshal.SizeOf<MEMORY_BASIC_INFORMATION>();

        while (current < limit)
        {
            if (Process.HasExited) throw new InvalidOperationException("Process has exited.");

            if (VirtualQueryEx(Process.Handle, (nint)current, out MEMORY_BASIC_INFORMATION mbi, mbiSize) == 0)
            {
                break;
            }

            if (IsReadableCommitted(mbi) && mbi.BaseAddress >= minAddr && (maxAddr <= 0 || mbi.BaseAddress <= maxAddr))
            {
                long regionSize = mbi.RegionSize;
                if (regionSize > 0 && regionSize <= int.MaxValue)
                {
                    byte[] buffer = new byte[(int)regionSize];
                    if (ReadProcessMemory(Process.Handle, mbi.BaseAddress, buffer, (nuint)buffer.Length, out nuint bytesRead) && bytesRead > 0)
                    {
                        int match = SearchPatternWithWildcards(buffer.AsSpan(0, (int)bytesRead), compiled);
                        if (match >= 0) return mbi.BaseAddress + match;
                    }
                }
            }

            if (mbi.RegionSize <= 0) break;
            current = (long)mbi.BaseAddress + (long)mbi.RegionSize;
        }

        return 0;
    }

    internal static byte?[] ConvertWildcardPattern(string pattern)
    {
        string clean = pattern.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
        if (clean.Length % 2 != 0) throw new InvalidDataException("Invalid hex pattern length.");

        byte?[] result = new byte?[clean.Length / 2];
        for (int i = 0; i < result.Length; i++)
        {
            ReadOnlySpan<char> pair = clean.AsSpan(i * 2, 2);
            result[i] = pair.SequenceEqual("??") ? null : Convert.ToByte(pair.ToString(), 16);
        }
        return result;
    }

    internal static int SearchPatternWithWildcards(ReadOnlySpan<byte> src, byte?[] pattern)
    {
        int limit = src.Length - pattern.Length + 1;
        if (limit <= 0) return -1;

        byte? first = pattern[0];
        for (int i = 0; i < limit; i++)
        {
            if (first.HasValue && src[i] != first.Value) continue;

            int j = pattern.Length - 1;
            while (j >= 1 && (!pattern[j].HasValue || src[i + j] == pattern[j]!.Value))
            {
                j--;
            }
            if (j == 0) return i;
        }
        return -1;
    }

    private static int SearchPattern(ReadOnlySpan<byte> src, ReadOnlySpan<byte> pattern)
    {
        return src.IndexOf(pattern);
    }

    private static List<int> SearchPatternMulti(ReadOnlySpan<byte> src, ReadOnlySpan<byte> pattern)
    {
        List<int> list = [];
        int offset = 0;
        while (offset <= src.Length - pattern.Length)
        {
            int idx = src[offset..].IndexOf(pattern);
            if (idx < 0) break;
            list.Add(offset + idx);
            offset += idx + 1;
        }
        return list;
    }

    public nint GetAddressForPattern(byte[] pattern, nint minAddr = 0, nint maxAddr = 0)
    {
        if (pattern.Length == 0) return 0;

        GetSystemInfo(out SYSTEM_INFO sysInfo);
        long current = Math.Max((long)sysInfo.MinimumApplicationAddress, (long)minAddr);
        long limit = maxAddr > 0
            ? Math.Min((long)sysInfo.MaximumApplicationAddress, (long)maxAddr)
            : (long)sysInfo.MaximumApplicationAddress;
        nuint mbiSize = (nuint)Marshal.SizeOf<MEMORY_BASIC_INFORMATION>();

        while (current < limit)
        {
            if (Process.HasExited) throw new InvalidOperationException("Process has exited.");

            if (VirtualQueryEx(Process.Handle, (nint)current, out MEMORY_BASIC_INFORMATION mbi, mbiSize) == 0)
            {
                break;
            }

            if (IsReadableCommitted(mbi) && mbi.BaseAddress >= minAddr && (maxAddr <= 0 || mbi.BaseAddress <= maxAddr))
            {
                long regionSize = mbi.RegionSize;
                if (regionSize > 0 && regionSize <= int.MaxValue)
                {
                    byte[] buffer = new byte[(int)regionSize];
                    if (ReadProcessMemory(Process.Handle, mbi.BaseAddress, buffer, (nuint)buffer.Length, out nuint bytesRead) && bytesRead > 0)
                    {
                        int match = SearchPattern(buffer.AsSpan(0, (int)bytesRead), pattern);
                        if (match >= 0) return mbi.BaseAddress + match;
                    }
                }
            }

            if (mbi.RegionSize <= 0) break;
            current = (long)mbi.BaseAddress + (long)mbi.RegionSize;
        }

        return 0;
    }

    public List<nint> GetAddressesForPattern(string pattern, nint minAddr = 0, nint maxAddr = 0)
    {
        return GetAddressesForPattern(pattern.HexStringToByteArray(), minAddr, maxAddr);
    }

    public List<nint> GetAddressesForPattern(byte[] pattern, nint minAddr = 0, nint maxAddr = 0)
    {
        List<nint> list = [];
        if (pattern.Length == 0) return list;

        GetSystemInfo(out SYSTEM_INFO sysInfo);
        long current = Math.Max((long)sysInfo.MinimumApplicationAddress, (long)minAddr);
        long limit = maxAddr > 0
            ? Math.Min((long)sysInfo.MaximumApplicationAddress, (long)maxAddr)
            : (long)sysInfo.MaximumApplicationAddress;
        nuint mbiSize = (nuint)Marshal.SizeOf<MEMORY_BASIC_INFORMATION>();

        while (current < limit)
        {
            if (Process.HasExited) throw new InvalidOperationException("Process has exited.");

            if (VirtualQueryEx(Process.Handle, (nint)current, out MEMORY_BASIC_INFORMATION mbi, mbiSize) == 0)
            {
                break;
            }

            if (IsReadableCommitted(mbi) && mbi.BaseAddress >= minAddr && (maxAddr <= 0 || mbi.BaseAddress <= maxAddr))
            {
                long regionSize = mbi.RegionSize;
                if (regionSize > 0 && regionSize <= int.MaxValue)
                {
                    byte[] buffer = new byte[(int)regionSize];
                    if (ReadProcessMemory(Process.Handle, mbi.BaseAddress, buffer, (nuint)buffer.Length, out nuint bytesRead) && bytesRead > 0)
                    {
                        foreach (int match in SearchPatternMulti(buffer.AsSpan(0, (int)bytesRead), pattern))
                        {
                            list.Add(mbi.BaseAddress + match);
                        }
                    }
                }
            }

            if (mbi.RegionSize <= 0) break;
            current = (long)mbi.BaseAddress + (long)mbi.RegionSize;
        }

        return list;
    }

    public nint GetAddressForStringInModule(string moduleName, string text, Encoding encoding)
    {
        byte[] bytes = encoding.GetBytes(text);
        return GetAddressForPatternInModule(moduleName, bytes);
    }

    public nint GetAddressForPatternInModule(string moduleName, string pattern)
    {
        return GetAddressForPatternInModule(moduleName, pattern.HexStringToByteArray());
    }

    public nint GetAddressForPatternInModule(string moduleName, byte[] pattern)
    {
        ProcessModule? processModule = FindModule(moduleName);
        if (processModule == null) return 0;

        nint baseAddress = processModule.BaseAddress;
        nint maxAddr = baseAddress + processModule.ModuleMemorySize;
        return GetAddressForPattern(pattern, baseAddress, maxAddr);
    }

    public nint GetAddressForPatternInModuleWithWildcards(string moduleName, string pattern)
    {
        ProcessModule? processModule = FindModule(moduleName);
        if (processModule == null) return 0;

        nint baseAddress = processModule.BaseAddress;
        nint maxAddr = baseAddress + processModule.ModuleMemorySize;
        return GetAddressForPatternWithWildcards(pattern, baseAddress, maxAddr);
    }

    public nint GetModuleBaseAddress(string moduleName)
    {
        return FindModule(moduleName)?.BaseAddress ?? 0;
    }

    private ProcessModule? FindModule(string moduleName)
    {
        foreach (ProcessModule module in Process.Modules)
        {
            if (module.FileName.Contains(moduleName, StringComparison.OrdinalIgnoreCase))
            {
                return module;
            }
        }
        return null;
    }

    public nint GetAddressForAddress(nint address, nint minAddr = 0, nint maxAddr = 0)
    {
        string pattern = HexHelper.InvertHexString(address.ToString("X16")).ToString("X16");
        return GetAddressForPattern(pattern, minAddr, maxAddr);
    }

    public nint GetAddressForAddressInModule(string moduleName, nint address)
    {
        string pattern = HexHelper.InvertHexString(address.ToString("X16")).ToString("X16");
        return GetAddressForPatternInModule(moduleName, pattern);
    }

    private static bool IsReadableCommitted(in MEMORY_BASIC_INFORMATION mbi)
    {
        return mbi.State == MemCommit &&
               mbi.Protect is PageReadWrite or PageExecuteRead or PageReadOnly or PageExecuteReadWrite;
    }
    #endregion

    #region Native Kernel32
    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORY_BASIC_INFORMATION
    {
        public nint BaseAddress;
        public nint AllocationBase;
        public uint AllocationProtect;
        public nint RegionSize;
        public uint State;
        public uint Protect;
        public uint Type;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SYSTEM_INFO
    {
        public ushort ProcessorArchitecture;
        public ushort Reserved;
        public uint PageSize;
        public nint MinimumApplicationAddress;
        public nint MaximumApplicationAddress;
        public nint ActiveProcessorMask;
        public uint NumberOfProcessors;
        public uint ProcessorType;
        public uint AllocationGranularity;
        public ushort ProcessorLevel;
        public ushort ProcessorRevision;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(nint hProcess, nint lpBaseAddress, [Out] byte[] lpBuffer, nuint nSize, out nuint lpNumberOfBytesRead);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteProcessMemory(nint hProcess, nint lpBaseAddress, [In] byte[] lpBuffer, nuint nSize, out nuint lpNumberOfBytesWritten);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern nuint VirtualQueryEx(nint hProcess, nint lpAddress, out MEMORY_BASIC_INFORMATION lpBuffer, nuint dwLength);

    [DllImport("kernel32.dll")]
    private static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool IsWow64Process(nint hProcess, [MarshalAs(UnmanagedType.Bool)] out bool wow64Process);
    #endregion

    #region IDisposable
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _process?.Dispose();
                _process = null;
            }
            _disposed = true;
        }
    }
    #endregion
}
