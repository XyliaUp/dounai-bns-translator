using System.Text;

namespace Bns.Memory;

public interface IMemoryReader
{
    nint GetAddressAtAddress(nint address, bool? is64bit = true);

    byte[] GetByteArrayAtAddress(nint address, int bufferSize);

    T GetAtAddress<T>(nint address) where T : struct;

    string GetStringAtAddress(nint address, Encoding? encoding = null, int bufferSize = 256);

    string GetStringValueAtAddress(nint address, Encoding? encoding = null, int bufferSize = 256, bool is64 = true);
}
