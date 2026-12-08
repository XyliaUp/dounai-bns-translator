namespace Bns.Core;

public static class ChatSourceModes
{
	public const string Api = "api", Memory = "memory";
	public static string Normalize(string? value) => value == Memory ? Memory : Api;
	public static bool IsMemory(string? value) => Normalize(value) == Memory;
	public static string Name(string? value) => IsMemory(value) ? "内存直读" : "截图 API";
}
