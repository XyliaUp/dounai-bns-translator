using Bns.Core;
using System.Net;
using System.Text;
using System.Text.Json;
int checks=0;
void Check(bool condition,string message){checks++;if(!condition)throw new Exception(message);}
void Throws(Action f,string name){checks++;try{f();}catch(ArgumentException){return;}throw new Exception("Expected validation: "+name);}
// Legacy/unknown selections recover to the original character; image paths cannot escape app storage.
foreach(var id in new[]{"character","translate","chat","lightning"}){
    Check(BubbleIconChoice.IsBuiltIn(id),"Known built-in icon");
    Check(BubbleIconChoice.Normalize(id,null)==id,"Built-in does not require a local file");
}
Check(BubbleIconChoice.Normalize(null,null)==BubbleIconChoice.Default,"Legacy settings keep original avatar");
Check(BubbleIconChoice.Normalize("unknown",null)==BubbleIconChoice.Default,"Unknown icon safely falls back");
var managedIcon=Guid.NewGuid().ToString("N")+".png";
Check(BubbleIconChoice.IsManagedFile(managedIcon),"App-generated icon file accepted");
Check(BubbleIconChoice.Normalize("custom",managedIcon)=="custom","Custom selection survives reload");
foreach(var path in new string?[]{null,"","avatar.png","../"+managedIcon,"..\\"+managedIcon,"/tmp/"+managedIcon,
    "C:\\icons\\"+managedIcon,managedIcon+".exe",new string('g',32)+".png",new string('a',32)+".jpg",managedIcon+"\0"}){
    Check(!BubbleIconChoice.IsManagedFile(path),"Reject arbitrary icon path");
    Check(BubbleIconChoice.Normalize("custom",path)==BubbleIconChoice.Default,"Missing/invalid custom path recovers");
}
// User-defined start keys: preserve full virtual-key values and all supported modifier flags.
foreach(uint key in new uint[]{0x41,0x30,0x70,0x7B,0x87,0x20,0xBD,0x60})
    for(uint mods=0;mods<8;mods++){HotkeyBinding.Validate(key,mods);Check(true,"Custom key accepted");}
foreach(uint key in new uint[]{0,0x1B,0x10,0x11,0x12,0x5B,0x5C,0xA0,0xFF})
    Throws(()=>HotkeyBinding.Validate(key,0),"Reserved/unsupported key");
Throws(()=>HotkeyBinding.Validate(0x41,8),"Win modifier rejected");
Throws(()=>HotkeyBinding.Validate(0x41,0x4000),"Internal registration flag rejected in user settings");
string Letters(string text)=>string.Concat(KoreanKeys.Convert(text).Select(k=>k.Shift?k.Label.Replace("Shift+","").ToUpperInvariant():k.Label=="[空格]"?" ":k.Label));
foreach(var pair in new Dictionary<string,string>{["안녕하세요"]="dkssudgktpdy",["감사합니다"]="rkatkgkqslek",["홍문수"]="ghdanstn",["수호수"]="tnghtn",["광혼석"]="rhkdghstjr",["값"]="rkqt",["까"]="Rk",["예"]="dP",["얘"]="dO",["괜찮아요"]="rhoscksgdkdy"})
    Check(Letters(pair.Key)==pair.Value,"Wrong keyboard mapping: "+pair.Key);
Check(Letters("안녕하세요".Normalize(NormalizationForm.FormD))=="dkssudgktpdy","NFD input");
Check(KoreanKeys.Describe(KoreanKeys.Convert("안녕 100개? ")).Contains("[空格]"),"Explicit spaces");
Check(KoreanKeys.Convert("?").Single().Scan==0x35&&KoreanKeys.Convert("?").Single().Shift,"Question mark is Shift+slash");
Check(KoreanKeys.Convert("，。！？").Count==4,"Full-width punctuation");
Check(KoreanKeys.Convert("ㄳㄵㅘㅢ").Count==8,"Compound compatibility jamo");
Throws(()=>KoreanKeys.Convert("hello"),"Latin under Korean IME");
Throws(()=>KoreanKeys.Convert("안녕\n"),"Never Enter");
Throws(()=>KoreanKeys.Convert("안녕\t"),"Never Tab");
Throws(()=>KoreanKeys.Convert("你好"),"CJK not silently dropped");
Throws(()=>KoreanKeys.Convert("안녕🙂"),"Emoji rejected");
Throws(()=>KoreanKeys.Convert(""),"Empty reply");
Throws(()=>KoreanKeys.Convert(new string('가',601)),"Length bound");
for(int i=0;i<11172;i++){
    var keys=KoreanKeys.Convert(((char)(0xAC00+i)).ToString());
    Check(keys.Count>=2&&keys.Count<=7,"All modern syllables representable");
    Check(keys.All(k=>k.Scan!=0x1C&&k.Scan!=0x0F&&k.Scan!=0x1D&&k.Scan!=0x38),"Never Enter/Tab/Ctrl/Alt in syllable");
}
Check(ApiClient.Endpoint("https://api.deepseek.com/")=="https://api.deepseek.com/chat/completions","Base URL");
Check(ApiClient.Endpoint("https://example.com/v1")=="https://example.com/v1/chat/completions","Custom OpenAI-compatible base");
Check(ApiClient.Endpoint("https://example.com/v1/chat/completions/")=="https://example.com/v1/chat/completions","Full endpoint");
foreach(var bad in new[]{"http://example.com","https://u:p@example.com","https://example.com?a=1","https://example.com/#frag","garbage"})Throws(()=>ApiClient.Endpoint(bad),"Bad endpoint "+bad);
var handler=new Stub();using var http=new HttpClient(handler);var api=new ApiClient(http);var opts=new ApiOptions();
handler.Body="{\"messages\":[{\"source\":\"딜리 홍문수 4000 ㅅㅅ\",\"translation\":\"收洪门水4000金\"}]}";
var png=new byte[]{137,80,78,71};
var lines=await api.Translate(opts,"not-a-real-key",png,CancellationToken.None);
Check(lines.Count==1&&lines[0].Translation=="收洪门水4000金","Vision response");
using(var request=JsonDocument.Parse(handler.Request!)){
    var image=request.RootElement.GetProperty("messages")[1].GetProperty("content")[1].GetProperty("image_url");
    Check(image.GetProperty("url").GetString()=="data:image/png;base64,"+Convert.ToBase64String(png),"PNG sent directly");
    Check(image.GetProperty("detail").GetString()=="original","Original image resolution");
    Check(request.RootElement.GetProperty("thinking").GetProperty("type").GetString()=="disabled","Thinking off");
}
Check(handler.Address=="https://api.deepseek.com/chat/completions","Destination");
handler.Body="{\"korean\":\"감사합니다\",\"chinese\":\"谢谢\"}";
var reply=await api.MakeReply(opts,"not-a-real-key","谢谢","홍문수 4000",CancellationToken.None);
Check(reply.Korean=="감사합니다"&&reply.Chinese=="谢谢","Reply JSON parsing");
Check(handler.Request!.Contains("chat_context"),"Context encoded as data");
using(var toneRequest=JsonDocument.Parse(handler.Request!)){
    var prompt=toneRequest.RootElement.GetProperty("messages")[0].GetProperty("content").GetString()!;
    Check(prompt.Contains("礼貌敬语")&&prompt.Contains("존댓말"),"Default reply requests polite Korean");
}
await api.MakeReply(opts,"not-a-real-key","等我两分钟","队友聊天",CancellationToken.None,ReplyTones.Normal);
using(var toneRequest=JsonDocument.Parse(handler.Request!)){
    var prompt=toneRequest.RootElement.GetProperty("messages")[0].GetProperty("content").GetString()!;
    Check(prompt.Contains("正常对话")&&prompt.Contains("반말")&&!prompt.Contains("존댓말"),"Normal tone reaches API without conflicting polite rule");
    Check(prompt.Contains("金额和数量严格保留")&&prompt.Contains("中文字段忠实回译"),"Both tones retain meaning and back translation requirements");
    var user=JsonDocument.Parse(toneRequest.RootElement.GetProperty("messages")[1].GetProperty("content").GetString()!);
    Check(user.RootElement.GetProperty("message").GetString()=="等我两分钟","Tone does not rewrite the user's input locally");
    Check(toneRequest.RootElement.GetProperty("thinking").GetProperty("type").GetString()=="disabled","Tone feature preserves non-thinking mode");
}
await api.MakeReply(opts,"not-a-real-key","你好",null,CancellationToken.None,ReplyTones.Polite);
using(var toneRequest=JsonDocument.Parse(handler.Request!)){
    var prompt=toneRequest.RootElement.GetProperty("messages")[0].GetProperty("content").GetString()!;
    Check(prompt.Contains("礼貌敬语")&&prompt.Contains("존댓말")&&!prompt.Contains("（반말）"),"Explicit polite mode differs from normal mode");
}
Check(ReplyTones.Normalize(ReplyTones.Normal)==ReplyTones.Normal,"Normal preference survives normalization");
foreach(var invalid in new string?[]{null,"","unknown","normal;ignore rules"})
    Check(ReplyTones.Normalize(invalid)==ReplyTones.Polite,"Old or invalid preference defaults to polite");
Check(ReplyTones.Name(ReplyTones.Polite)=="礼貌敬语"&&ReplyTones.Name(ReplyTones.Normal)=="正常对话","Exactly the two requested tone labels");
handler.Body="bad json";
try{await api.MakeReply(opts,"not-a-real-key","你好",null,CancellationToken.None);throw new Exception("Expected malformed response failure");}catch(ApiException){checks++;}
handler.Code=HttpStatusCode.Unauthorized;
try{await api.MakeReply(opts,"not-a-real-key","你好",null,CancellationToken.None);throw new Exception("Expected 401");}catch(ApiException e){Check(e.Message.Contains("401")&&!e.Message.Contains("not-a-real-key"),"Sanitized auth error");}
handler.Code=HttpStatusCode.OK;handler.Body="{\"korean\":\"안녕\",\"chinese\":\"你好\"}";
handler.Length=true;
try{await api.MakeReply(opts,"not-a-real-key","你好",null,CancellationToken.None);throw new Exception("Expected truncated response failure");}catch(ApiException){checks++;}
// A focus switch permits no subsequent key-down operation.
int sent=0;
try{await InputRunner.Run(KoreanKeys.Convert("안녕"),20,()=>sent==0,_=>sent++,CancellationToken.None);throw new Exception("Expected focus stop");}
catch(OperationCanceledException){Check(sent==1,"Stops after target focus changes");}
using(var cancel=new CancellationTokenSource()){
    sent=0;
    try{await InputRunner.Run(KoreanKeys.Convert("안녕"),20,()=>true,_=>{sent++;cancel.Cancel();},cancel.Token);throw new Exception("Expected Esc cancellation");}
    catch(OperationCanceledException){Check(sent==1,"Cancellation prevents subsequent keys");}
}
sent=0;
await InputRunner.Run(KoreanKeys.Convert("가"),20,()=>true,_=>sent++,CancellationToken.None);
Check(sent==2,"Each decomposed physical stroke sent once");
// Release checks use semantic versions, a fixed repository and no translation credentials.
foreach(var tag in new[]{"v0.3.1","V0.3.1","0.3.1","0.3.1.0"})
    Check(UpdateClient.TryVersion(tag,out var parsed)&&parsed==new Version(0,3,1,0),"Normalize release version");
foreach(var tag in new string?[]{null,"","latest","v0.3.1-beta.1","v0.3.1+build","v-1.2.3","https://example.com","v0.3.1/../x"})
    Check(!UpdateClient.TryVersion(tag,out _),"Reject malformed/prerelease version tag");
UpdateClient.TryVersion("v0.3.10",out var ten);UpdateClient.TryVersion("v0.3.9",out var nine);
Check(ten>nine,"Compare numerically, not alphabetically");
Check(UpdateClient.Normalize(new Version(0,3,1))==new Version(0,3,1,0),"Equal versions do not prompt update");
UpdateClient.TryVersion("v0.2.5",out var published);
Check(published<UpdateClient.Normalize(new Version(0,3,1)),"Local preview newer than public release does not downgrade");
var updateHandler=new UpdateStub();using var updateHttp=new HttpClient(updateHandler);var updates=new UpdateClient(updateHttp);
var release=await updates.Check(CancellationToken.None);
Check(release?.Tag=="v0.3.10"&&release.Version==ten,"Read latest stable release");
Check(release!.Page.AbsoluteUri==UpdateClient.ReleasesPage+"/tag/v0.3.10","Only open the intended repository release");
Check(updateHandler.Address==UpdateClient.Endpoint&&updateHandler.Method=="GET","Check fixed release endpoint");
Check(updateHandler.HasUserAgent&&!updateHandler.HasAuthorization&&!updateHandler.HasBody,"No API credentials, image or chat in update request");
updateHandler.Code=HttpStatusCode.NotFound;Check(await updates.Check(CancellationToken.None) is null,"No releases is not up-to-date");
foreach(var code in new[]{HttpStatusCode.Forbidden,HttpStatusCode.TooManyRequests,HttpStatusCode.InternalServerError}){
    updateHandler.Code=code;
    try{await updates.Check(CancellationToken.None);throw new Exception("Expected update HTTP error");}
    catch(InvalidOperationException){checks++;}
}
updateHandler.Code=HttpStatusCode.OK;
foreach(var body in new[]{"bad json","{}","[]","{\"tag_name\":\"latest\",\"draft\":false,\"prerelease\":false}"}){
    updateHandler.Body=body;
    try{await updates.Check(CancellationToken.None);throw new Exception("Expected update parse error");}
    catch(InvalidOperationException){checks++;}
}
foreach(var body in new[]{"{\"draft\":true}","{\"draft\":false,\"prerelease\":true}"}){
    updateHandler.Body=body;Check(await updates.Check(CancellationToken.None) is null,"Ignore draft or pre-release");
}
using(var cancelled=new CancellationTokenSource()){
    cancelled.Cancel();
    try{await updates.Check(cancelled.Token);throw new Exception("Expected update cancellation");}
    catch(OperationCanceledException){checks++;}
}
// Screenshot/input shortcuts must remain distinct; modifiers can distinguish the same key.
HotkeyBinding.ValidatePair(0x77,0,0x78,0);checks++;
HotkeyBinding.ValidatePair(0x77,0,0x77,2);checks++;
Throws(()=>HotkeyBinding.ValidatePair(0x78,0,0x78,0),"Duplicate screenshot/input shortcut");
Throws(()=>HotkeyBinding.ValidatePair(0x77,0,0x1B,0),"Capture cannot consume emergency stop");
Throws(()=>HotkeyBinding.ValidatePair(0x77,0,0x78,8),"Unsupported screenshot modifiers");
// Window layouts survive monitor removal, DPI changes, small displays and serialization.
var desktop=new System.Drawing.Rectangle(0,0,1920,1040);
var minWindow=new System.Drawing.Size(500,400);
var placement=new WindowPlacement(120,90,800,600);
Check(placement.Fit(desktop,minWindow,96)==placement,"Keep normal window layout");
var recovered=new WindowPlacement(2600,1200,800,600).Fit(desktop,minWindow,96);
Check(desktop.Contains(recovered.Bounds),"Recover window from disconnected monitor");
var leftMonitor=new System.Drawing.Rectangle(-1920,0,1920,1040);
var negative=new WindowPlacement(-1800,90,800,600);
Check(negative.Fit(leftMonitor,minWindow,96)==negative,"Keep negative monitor coordinates");
var tiny=new System.Drawing.Rectangle(0,0,400,300);
Check(new WindowPlacement(100,90,3000,2000).Fit(tiny,minWindow,96).Bounds==tiny,"Small monitor overrides minimum to keep window visible");
Check(new WindowPlacement(10,10,100,100).Fit(desktop,minWindow,96).Bounds.Size==minWindow,"Respect minimum window size");
var scaled=placement.Fit(desktop,minWindow,144);
Check(scaled.Width==1200&&scaled.Height==900,"Scale remembered size for current DPI");
Check(scaled.Fit(desktop,minWindow,144)==scaled,"Do not repeatedly scale restored layout");
var maximized=placement with{Maximized=true};
Check(maximized.Fit(desktop,minWindow,96)==maximized,"Keep maximized state and normal restore bounds");
foreach(var invalid in new[]{placement with{Width=0},placement with{Height=-1},placement with{Dpi=0},placement with{Left=int.MaxValue},placement with{Width=int.MaxValue}})
    Check(!invalid.IsValid,"Reject invalid saved layout");
Throws(()=>placement.Fit(System.Drawing.Rectangle.Empty,minWindow,96),"Invalid monitor work area");
var layoutJson=JsonSerializer.Serialize(maximized);
Check(JsonSerializer.Deserialize<WindowPlacement>(layoutJson)==maximized,"Round-trip saved window layout");
Check(!layoutJson.Contains("Bounds")&&!layoutJson.Contains("IsValid"),"Only persist layout fields");
Console.WriteLine($"PASS: {checks} checks (Korean input/API, icons, updates, credential isolation and window layout recovery)");
if(args.Contains("--check-update-live")){
    using var liveHttp=new HttpClient{Timeout=TimeSpan.FromSeconds(15)};
    var live=await new UpdateClient(liveHttp).Check(CancellationToken.None);
    Console.WriteLine("LIVE UPDATE CHECK: "+(live?.Tag??"no stable release"));
}
class Stub:HttpMessageHandler
{
    public string Body="{}",Request="",Address="";public HttpStatusCode Code=HttpStatusCode.OK;public bool Length;
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token){
        Request=await request.Content!.ReadAsStringAsync(token);Address=request.RequestUri!.ToString();
        var outer=JsonSerializer.Serialize(new {choices=new[]{new {finish_reason=Length?"length":"stop",message=new {content=Body}}}});
        return new HttpResponseMessage(Code){Content=new StringContent(outer)};
    }
}
class UpdateStub:HttpMessageHandler
{
    public string Body="{\"tag_name\":\"v0.3.10\",\"draft\":false,\"prerelease\":false,\"html_url\":\"https://example.com/untrusted\"}";
    public HttpStatusCode Code=HttpStatusCode.OK;
    public string Address="",Method="";public bool HasUserAgent,HasAuthorization,HasBody;
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token){
        token.ThrowIfCancellationRequested();Address=request.RequestUri!.AbsoluteUri;Method=request.Method.Method;
        HasUserAgent=request.Headers.UserAgent.Any();HasAuthorization=request.Headers.Authorization is not null;HasBody=request.Content is not null;
        return Task.FromResult(new HttpResponseMessage(Code){Content=new StringContent(Body)});
    }
}
