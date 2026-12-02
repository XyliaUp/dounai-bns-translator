using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Bns.Core;

public sealed record LatestRelease(string Tag,Version Version,Uri Page);

public sealed class UpdateClient(HttpClient http)
{
    public const string RepositoryPage="https://github.com/canysx/dounai-bns-translator";
    public const string ReleasesPage=RepositoryPage+"/releases";
    public const string Endpoint="https://api.github.com/repos/canysx/dounai-bns-translator/releases/latest";

    public static bool TryVersion(string? tag,out Version version)
    {
        version=new Version(0,0,0,0);
        if(string.IsNullOrWhiteSpace(tag)||tag.Length>40)return false;
        var value=tag.Trim();if(value.StartsWith('v')||value.StartsWith('V'))value=value[1..];
        if(!Version.TryParse(value,out var parsed))return false;
        version=Normalize(parsed);return true;
    }
    public static Version Normalize(Version version)=>new(version.Major,version.Minor,Math.Max(0,version.Build),Math.Max(0,version.Revision));

    // A separate request has no dependency on API settings, credentials, screenshots or chat.
    public async Task<LatestRelease?> Check(CancellationToken token)
    {
        using var request=new HttpRequestMessage(HttpMethod.Get,Endpoint);
        request.Headers.UserAgent.ParseAdd("Dounai-BNS-Translator-UpdateChecker/1.0");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        using var response=await http.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,token);
        if(response.StatusCode==HttpStatusCode.NotFound)return null;
        if(response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
            throw new InvalidOperationException("GitHub 暂时限制了检查频率，请稍后重试，或手动打开发布页面。");
        if(!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"暂时无法检查更新（HTTP {(int)response.StatusCode}），请稍后重试。");
        string? tag;
        try{
            await response.Content.LoadIntoBufferAsync(512*1024,token);
            using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));var root=json.RootElement;
            if(root.GetProperty("draft").GetBoolean()||root.GetProperty("prerelease").GetBoolean())return null;
            tag=root.GetProperty("tag_name").GetString();
        }catch(Exception e) when(e is JsonException or KeyNotFoundException or InvalidOperationException){
            throw new InvalidOperationException("更新信息格式异常，请稍后重试或手动查看发布页面。",e);
        }
        if(!TryVersion(tag,out var version))throw new InvalidOperationException("发布版本号无法识别，请手动查看 GitHub 发布页面。");
        // The destination is derived only from this fixed repository and a validated version tag.
        return new LatestRelease(tag!,version,new Uri(ReleasesPage+"/tag/"+Uri.EscapeDataString(tag!)));
    }
}
