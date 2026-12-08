using System.Text;

namespace Bns.Memory;

public interface IMemoryWriter
{
    void ReplaceAtAddress(nint address, string replacementBuffer, int offset = 0);

    void ReplaceAtAddress(nint address, byte[] replacementBuffer, int offset = 0);

    void ReplaceStringAtAddress(nint address, string text, Encoding encoding, int offset = 0);

    void ReplaceAtAddressSecure(nint address, string expectedBuffer, string replacementBuffer, int offset = 0);

    void ReplaceAtAddressSecure(nint address, byte[] expectedBuffer, byte[] replacementBuffer, int offset = 0);
}
