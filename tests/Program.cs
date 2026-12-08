using Bns.Core;
using Bns.Memory;
using System.Buffers.Binary;
using System.Net;
using System.Runtime.CompilerServices;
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
// MemoryEditLib: RIP-relative target, wildcard search, std::wstring (SSO + heap), World+1752 std::vector<ChatHistory*>, ring buffer wrap-around.
Check(HexHelper.CalculateTarget(unchecked((nint)0x140001000),0x100,7)==unchecked((nint)0x140001107),"RIP-relative target calculation");
{
    var mem=new FakeMemoryReader();
    const nint worldAddr=0x100000;
    const nint vecBufAddr=0x200000;
    const nint tab1Addr=0x300000;
    const nint tab2Addr=0x400000;
    const nint heapStr1=0x500000;
    const nint heapStr2=0x510000;
    const nint heapStr3=0x520000;
    const nint heapStr4=0x530000;
    const nint heapStr5=0x540000;
    const nint heapStr6=0x550000;
    const nint heapStr7=0x560000;
    const nint heapStr8=0x570000;
    const nint heapStr9=0x580000;
    const nint heapStr10=0x590000;
    const nint heapStr11=0x5A0000;

    var layout=ChatHistoryLayout.BnsrUe4;
    Check(layout.OffsetBufferBottom==0x10680&&layout.OffsetName==0x10B30&&layout.OffsetNotReadCount==0x10B9A&&layout.OffsetTabOrder==0x10B9C,"Derived UE4 layout offsets");
    Check(ChatHistoryLayout.Legacy.OffsetBufferBottom==0xBB80&&ChatHistoryLayout.Legacy.OffsetName==0xBFF0&&ChatHistoryLayout.Legacy.OffsetNotReadCount==0xC056&&ChatHistoryLayout.Legacy.OffsetTabOrder==0xC058,"Derived legacy layout offsets");

    // World + 1752 (0x6D8): std::vector<ChatHistory*> with 2 tabs
    mem.WriteInt64(worldAddr+1752,vecBufAddr);
    mem.WriteInt64(worldAddr+1752+8,vecBufAddr+16);
    mem.WriteInt64(vecBufAddr,tab1Addr);
    mem.WriteInt64(vecBufAddr+8,tab2Addr);

    // Tab 1: normal non-wrapped ring buffer (top=1 oldest, bottom=2 newest inclusive -> slots 1, 2)
    mem.WriteChatMessage(tab1Addr+1*layout.ChatMessageSize,
        text:"안녕하세요 홍문수 4000 ㅅㅅ",textHeap:heapStr1,
        name:"딜리",nameHeap:heapStr2,
        chatName:"일반",chatNameHeap:heapStr3,
        extra:"extra-long-metadata-payload",extraHeap:heapStr4,
        worldId:2501,channelType:5,from:0x1122334455667788UL,receivedTime:1796751426L,language:1);
    mem.WriteChatMessage(tab1Addr+2*layout.ChatMessageSize,
        text:"짧은글",textHeap:heapStr5,
        name:"豆奶",nameHeap:heapStr6,
        chatName:"",chatNameHeap:0,
        extra:"",extraHeap:0,
        worldId:2501,channelType:7,from:42UL,receivedTime:1796751430L,language:2);
    mem.WriteInt32(tab1Addr+layout.OffsetBufferBottom,2);
    mem.WriteInt32(tab1Addr+layout.OffsetBufferTop,1);
    mem.WriteInt32(tab1Addr+layout.OffsetType,2);
    mem.WriteStdWString(tab1Addr+layout.OffsetName,"全体",0);
    mem.WriteByte(tab1Addr+layout.OffsetSearchFilter+3,1);
    mem.WriteInt16(tab1Addr+layout.OffsetNotReadCount,4);
    mem.WriteInt32(tab1Addr+layout.OffsetTabOrder,0);

    // Tab 2: wrapped ring buffer (top=599 oldest, bottom=0 newest inclusive -> slots 599, 0)
    mem.WriteChatMessage(tab2Addr+599*layout.ChatMessageSize,
        text:"wrapped-oldest-message-long",textHeap:heapStr7,
        name:"P1",nameHeap:heapStr8,
        chatName:"파티",chatNameHeap:heapStr9,
        extra:"",extraHeap:0,
        worldId:2501,channelType:9,from:1001UL,receivedTime:100L,language:1);
    mem.WriteChatMessage(tab2Addr+0*layout.ChatMessageSize,
        text:"newest",textHeap:heapStr10,
        name:"P2",nameHeap:heapStr11,
        chatName:"파티",chatNameHeap:heapStr9,
        extra:"",extraHeap:0,
        worldId:2501,channelType:9,from:1002UL,receivedTime:200L,language:1);
    mem.WriteInt32(tab2Addr+layout.OffsetBufferBottom,0);
    mem.WriteInt32(tab2Addr+layout.OffsetBufferTop,599);
    mem.WriteInt32(tab2Addr+layout.OffsetType,3);
    mem.WriteStdWString(tab2Addr+layout.OffsetName,"파티",0);
    mem.WriteInt16(tab2Addr+layout.OffsetNotReadCount,0);
    mem.WriteInt32(tab2Addr+layout.OffsetTabOrder,1);

    Check(ChatHistoryReader.DetectLayout(mem,worldAddr).ChannelOptionCount==74,"Auto-detect baseline channel count");
    var histories=ChatHistoryReader.ReadChatHistoryList(mem,worldAddr);
    Check(histories.Count==2,"Read 2 ChatHistory tabs from World+1752");
    var t1=histories[0];
    Check(t1.Name=="全体"&&t1.Type==2&&t1.NotReadCount==4&&t1.TabOrder==0&&t1.SearchFilter[3]&&!t1.SearchFilter[0],"Tab 1 metadata fields");
    Check(t1.Messages.Count==2,"Tab 1 non-wrapped message count");
    Check(t1.Messages[0].Text=="안녕하세요 홍문수 4000 ㅅㅅ"&&t1.Messages[0].Name=="딜리"&&t1.Messages[0].ChatName=="일반"&&t1.Messages[0].Extra=="extra-long-metadata-payload","Tab 1 msg 0 FStrings");
    Check(t1.Messages[0].WorldId==2501&&t1.Messages[0].ChannelType==GameMessageCategoryType.ChatOne&&t1.Messages[0].From==0x1122334455667788UL&&t1.Messages[0].ReceivedTime==1796751426L&&t1.Messages[0].Language==1,"Tab 1 msg 0 scalar fields");
    Check(t1.Messages[1].Text=="짧은글"&&t1.Messages[1].Name=="豆奶"&&t1.Messages[1].ChannelType==GameMessageCategoryType.ChatWorld,"Tab 1 msg 1 FStrings");
    Check(Enum.GetValues<GameMessageCategoryType>().Length==74&&(int)GameMessageCategoryType.ChatPartySearch==11&&(int)GameMessageCategoryType.CombatPower==73,"GameMessageCategoryType enum values");

    var t2=histories[1];
    Check(t2.Name=="파티"&&t2.TabOrder==1&&t2.Messages.Count==2,"Tab 2 wrapped ring buffer count");
    Check(t2.Messages[0].Text=="wrapped-oldest-message-long"&&t2.Messages[0].ReceivedTime==100L,"Tab 2 wrapped oldest slot 599 first");
    Check(t2.Messages[1].Text=="newest"&&t2.Messages[1].ReceivedTime==200L,"Tab 2 wrapped newest slot 0 second");
}
// ChatSourceModes normalization and mutually exclusive mode checks + text-only TranslateTexts.
Check(ChatSourceModes.Normalize(ChatSourceModes.Memory)==ChatSourceModes.Memory&&ChatSourceModes.IsMemory(ChatSourceModes.Memory),"Memory mode recognized");
foreach(var mode in new string?[]{null,"",ChatSourceModes.Api,"unknown"})
    Check(ChatSourceModes.Normalize(mode)==ChatSourceModes.Api&&!ChatSourceModes.IsMemory(mode),"Default/invalid mode falls back to API");
Check(ChatSourceModes.Name(ChatSourceModes.Api)=="截图 API"&&ChatSourceModes.Name(ChatSourceModes.Memory)=="内存直读","Mode labels");
handler.Code=HttpStatusCode.OK;handler.Length=false;
handler.Body="{\"messages\":[{\"source\":\"[일반] 딜리: 홍문수 4000 ㅅㅅ\",\"translation\":\"[普通] 딜리: 收洪门水 4000\"}]}";
var manySources=Enumerable.Range(1,120).Select(i=>$"msg-{i}").ToList();
await api.TranslateTexts(opts,"not-a-real-key",manySources,CancellationToken.None);
Check(handler.Request!.Contains("msg-120")&&!handler.Request.Contains("\"msg-1\""),"TranslateTexts sends latest 100 messages");
var memTranslated=await api.TranslateTexts(opts,"not-a-real-key",["[일반] 딜리: 홍문수 4000 ㅅㅅ"],CancellationToken.None);
Check(memTranslated.Count==1&&memTranslated[0].Translation.Contains("洪门水"),"Text-only translation for memory-read chat");
{
    var badFStr=new byte[16];
    BinaryPrimitives.WriteInt64LittleEndian(badFStr.AsSpan(0,8),0x100);
    BinaryPrimitives.WriteInt32LittleEndian(badFStr.AsSpan(8,4),5);
    BinaryPrimitives.WriteInt32LittleEndian(badFStr.AsSpan(12,4),5);
    Check(ChatHistoryReader.ReadFString(new FakeMemoryReader(),badFStr)=="","Reject non-user-space FString pointer");
}
// BNS rich-text markup stripping (item links, font tags, icons, HTML entities) while preserving normal text.
Check(ChatTextCleaner.Clean("<link id='item-name:1267b5.1.0' name=\"00008130.UI.Hypertext_Item_Grade1\"><font name=\"00008130.Program.Fontset_ItemGrade_5\">+3 자운 신공패</font></font></link>")=="+3 자운 신공패","Strip item link and font tags");
Check(ChatTextCleaner.Clean("팔아요 <image path=\"00009076.Icon\"/><br/> 5000금 &amp; 흥정가능")=="팔아요 5000금 & 흥정가능","Strip image/br tags and decode entities");
Check(ChatTextCleaner.Clean("gg <3 1 < 2")=="gg <3 1 < 2","Preserve non-tag angle brackets");
Console.WriteLine($"PASS: {checks} checks (Korean input/API, icons, updates, credential isolation, window layout recovery and Bns.Memory chat reader)");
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
class FakeMemoryReader:IMemoryReader
{
    private readonly Dictionary<long,byte> _mem=[];
    public void WriteByte(nint addr,byte v)=>_mem[addr]=v;
    public void WriteBytes(nint addr,ReadOnlySpan<byte> data){for(int i=0;i<data.Length;i++)_mem[addr+i]=data[i];}
    public void WriteInt16(nint addr,short v){Span<byte> b=stackalloc byte[2];BinaryPrimitives.WriteInt16LittleEndian(b,v);WriteBytes(addr,b);}
    public void WriteInt32(nint addr,int v){Span<byte> b=stackalloc byte[4];BinaryPrimitives.WriteInt32LittleEndian(b,v);WriteBytes(addr,b);}
    public void WriteInt64(nint addr,long v){Span<byte> b=stackalloc byte[8];BinaryPrimitives.WriteInt64LittleEndian(b,v);WriteBytes(addr,b);}
    public void WriteUInt64(nint addr,ulong v){Span<byte> b=stackalloc byte[8];BinaryPrimitives.WriteUInt64LittleEndian(b,v);WriteBytes(addr,b);}
    public void WriteStdWString(nint addr,string text,nint heapAddr)
    {
        byte[] bytes=Encoding.Unicode.GetBytes(text+"\0");
        if(text.Length<=7&&heapAddr==0){
            WriteBytes(addr,bytes);
            WriteUInt64(addr+0x10,(ulong)text.Length);
            WriteUInt64(addr+0x18,7);
        }else{
            WriteBytes(heapAddr,bytes);
            WriteInt64(addr,heapAddr);
            WriteUInt64(addr+0x10,(ulong)text.Length);
            WriteUInt64(addr+0x18,(ulong)Math.Max(15,text.Length));
        }
    }
    public void WriteFString(nint addr,string text,nint heapAddr)
    {
        if(string.IsNullOrEmpty(text)||heapAddr==0){WriteInt64(addr,0);WriteInt32(addr+8,0);WriteInt32(addr+12,0);return;}
        byte[] bytes=Encoding.Unicode.GetBytes(text+"\0");
        WriteBytes(heapAddr,bytes);
        WriteInt64(addr,heapAddr);
        WriteInt32(addr+8,text.Length+1);
        WriteInt32(addr+12,text.Length+1);
    }
    public void WriteChatMessage(nint addr,string text,nint textHeap,string name,nint nameHeap,string chatName,nint chatNameHeap,string extra,nint extraHeap,short worldId,int channelType,ulong from,long receivedTime,int language)
    {
        WriteFString(addr+0x00,text,textHeap);
        WriteFString(addr+0x10,name,nameHeap);
        WriteFString(addr+0x20,chatName,chatNameHeap);
        WriteFString(addr+0x30,extra,extraHeap);
        WriteInt16(addr+0x40,worldId);
        WriteInt32(addr+0x44,channelType);
        WriteUInt64(addr+0x48,from);
        WriteInt64(addr+0x50,receivedTime);
        WriteInt32(addr+0x58,language);
    }
    public nint GetAddressAtAddress(nint address,bool? is64bit=true)=>(nint)BitConverter.ToInt64(GetByteArrayAtAddress(address,8),0);
    public byte[] GetByteArrayAtAddress(nint address,int bufferSize)
    {
        byte[] res=new byte[bufferSize];
        for(int i=0;i<bufferSize;i++)if(_mem.TryGetValue(address+i,out byte b))res[i]=b;
        return res;
    }
    public T GetAtAddress<T>(nint address) where T:struct
    {
        byte[] buf=GetByteArrayAtAddress(address,Unsafe.SizeOf<T>());
        return Unsafe.ReadUnaligned<T>(ref buf[0]);
    }
    public string GetStringAtAddress(nint address,Encoding? encoding=null,int bufferSize=256)
    {
        encoding??=Encoding.Unicode;
        string s=encoding.GetString(GetByteArrayAtAddress(address,bufferSize));
        int idx=s.IndexOf('\0');return idx>=0?s[..idx]:s;
    }
    public string GetStringValueAtAddress(nint address,Encoding? encoding=null,int bufferSize=256,bool is64=true)=>GetStringAtAddress(GetAddressAtAddress(address,is64),encoding,bufferSize);
}
