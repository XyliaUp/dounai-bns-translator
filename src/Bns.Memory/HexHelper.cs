using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Bns.Memory;

public static class HexHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint CalculateTarget(nint eip, int relative, int size)
    {
        return eip + size + relative;
    }

    internal static nint InvertHexString(this string input)
    {
        byte[] array = HexToBytes(input);
        Array.Reverse(array);
        return new nint(long.Parse(ByteArrayToString(array), NumberStyles.HexNumber));
    }

    internal static string ByteArrayToString(this byte[] ba, string separator = "")
    {
        return BitConverter.ToString(ba).Replace("-", separator);
    }

    internal static byte[] HexToBytes(this string input)
    {
        int num = input.Length / 2;
        byte[] array = new byte[num];
        using StringReader stringReader = new(input);
        for (int i = 0; i < num; i++)
        {
            array[i] = Convert.ToByte(new string([(char)stringReader.Read(), (char)stringReader.Read()]), 16);
        }
        return array;
    }

    internal static byte[] HexStringToByteArray(this string text)
    {
        text = text.Trim();
        string[] array = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (array.Length == 1)
        {
            text = SpacesBetweenHexString(text);
            array = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }
        if (array.Length != 0 && array[0].Length > 2)
        {
            throw new InvalidDataException();
        }
        byte[] result = new byte[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            try
            {
                result[i] = (byte)Convert.ToInt32(array[i], 16);
            }
            catch
            {
                throw new InvalidDataException();
            }
        }
        return result;
    }

    public static string SpacesBetweenHexString(this string orig)
    {
        if (orig.Length % 2 != 0)
        {
            return string.Empty;
        }
        StringBuilder sb = new();
        for (int i = 0; i < orig.Length; i += 2)
        {
            if (i != 0)
            {
                sb.Append(' ');
            }
            sb.Append(orig.AsSpan(i, 2));
        }
        return sb.ToString();
    }
}
