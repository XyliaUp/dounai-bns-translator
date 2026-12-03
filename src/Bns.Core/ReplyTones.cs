namespace Bns.Core;

public static class ReplyTones
{
    public const string Polite="polite",Normal="normal";
    public static string Normalize(string? value)=>value==Normal?Normal:Polite;
    public static string Name(string? value)=>Normalize(value)==Normal?"正常对话":"礼貌敬语";
    public static string Instruction(string? value)=>Normalize(value)==Normal
        ?"回复语气：正常对话。使用熟人和队友之间自然、直接的日常韩语口语（반말），不要刻意使用敬语或统一添加 요、습니다 等礼貌结尾。保持友好，不擅自增加亲昵称呼、嘲讽、粗话或挑衅。"
        :"回复语气：礼貌敬语。使用对陌生人、交易对象适合的自然韩语敬语（존댓말），以礼貌的 해요体等表达为主，按语境使用敬语结尾。不要使用半语，也不要变成生硬的商务公文。";
}
