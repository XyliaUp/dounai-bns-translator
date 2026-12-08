using System.Text;

namespace Bns.Memory;

public interface IPatternFinder
{
    nint GetAddressForAddress(nint address, nint minAddr = 0, nint maxAddr = 0);

    nint GetAddressForString(string text, Encoding encoding, nint minAddr = 0, nint maxAddr = 0);

    List<nint> GetAddressesForString(string text, Encoding encoding, nint minAddr = 0, nint maxAddr = 0);

    nint GetAddressForPattern(string pattern, nint minAddr = 0, nint maxAddr = 0);

    nint GetAddressForPatternWithWildcards(string pattern, nint minAddr = 0, nint maxAddr = 0);

    nint GetAddressForPattern(byte[] pattern, nint minAddr = 0, nint maxAddr = 0);

    List<nint> GetAddressesForPattern(string pattern, nint minAddr = 0, nint maxAddr = 0);

    List<nint> GetAddressesForPattern(byte[] pattern, nint minAddr = 0, nint maxAddr = 0);

    nint GetAddressForAddressInModule(string moduleName, nint address);

    nint GetAddressForStringInModule(string moduleName, string text, Encoding encoding);

    nint GetAddressForPatternInModule(string moduleName, string pattern);

    nint GetAddressForPatternInModule(string moduleName, byte[] pattern);

    nint GetAddressForPatternInModuleWithWildcards(string moduleName, string pattern);

    nint GetModuleBaseAddress(string moduleName);
}
