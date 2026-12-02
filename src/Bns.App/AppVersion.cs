namespace Bns.App;

internal static class AppVersion
{
    internal static Version Current=>typeof(AppVersion).Assembly.GetName().Version??new Version(0,0,0);
    internal static string Text=>$"{Current.Major}.{Current.Minor}.{Math.Max(0,Current.Build)}";
    internal static string Label=>"v"+Text;
}
