namespace Bns.Core;

public static class BubbleIconChoice
{
    public const string Default="character",Custom="custom";
    public static bool IsBuiltIn(string? id)=>id is Default or "translate" or "chat" or "lightning";
    // Only app-generated names may be resolved within the managed icon directory.
    public static bool IsManagedFile(string? name)=>name is {Length:36}
        &&name.EndsWith(".png",StringComparison.Ordinal)
        &&Guid.TryParseExact(name[..32],"N",out _);
    public static string Normalize(string? id,string? customFile)=>
        IsBuiltIn(id)?id!:id==Custom&&IsManagedFile(customFile)?Custom:Default;
}
