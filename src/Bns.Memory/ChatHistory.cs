using System.Buffers.Binary;
using System.Text;

namespace Bns.Memory;
public enum GameMessageCategoryType
{
	None = 0,
	ChatSight = 1,
	ChatParty = 2,
	ChatTeam = 3,
	ChatTeamLeader = 4,
	ChatOne = 5,
	ChatInDomain = 6,
	ChatWorld = 7,
	ChatFaction = 8,
	ChatGuild = 9,
	ChatGuildManager = 10,
	ChatPartySearch = 11,
	ChatNpc = 12,
	ChatGodsayNormal = 13,
	ChatGodsayCampaign = 14,
	ChatGodsayEmergency = 15,
	ChatFieldDungeon = 16,
	ChatQqC2c = 17,
	ChatQqGroup = 18,
	ChatGuildSearch = 19,
	ChatWatch = 20,
	ChatFriends = 21,
	Default = 22,
	Warning = 23,
	Info = 24,
	Party = 25,
	PartyMatch = 26,
	Team = 27,
	Faction = 28,
	Guild = 29,
	GuildMatch = 30,
	Exhaustion = 31,
	ExhaustionPc = 32,
	ExpAcquisition = 33,
	ExpLoss = 34,
	Levelup = 35,
	MoneyAcquisition = 36,
	MoneyLoss = 37,
	ItemAcquisition = 38,
	ItemLoss = 39,
	SkillBuildUpPointAcquisition = 40,
	QuestAcquisition = 41,
	QuestComplete = 42,
	TalkSocial = 43,
	FieldDungeon = 44,
	Qq = 45,
	CombatNormal = 46,
	CombatCritical = 47,
	CombatHeal = 48,
	CombatDefend = 49,
	CombatParry = 50,
	CombatAbnormal = 51,
	CombatAttackedNormal = 52,
	CombatAttackedCritical = 53,
	CombatTargetHeal = 54,
	CombatTargetDefend = 55,
	CombatTargetAbnormal = 56,
	CombatOtherNormal = 57,
	CombatOtherCritical = 58,
	CombatOtherHeal = 59,
	CombatOtherDefend = 60,
	CombatOtherAbnormal = 61,
	CombatPartyNormal = 62,
	CombatPartyCritical = 63,
	CombatPartyHeal = 64,
	CombatPartyDefend = 65,
	CombatPartyAbnormal = 66,
	CombatPartyAttackedNormal = 67,
	CombatPartyAttackedCritical = 68,
	CombatPartyTargetDefend = 69,
	Mentoring = 70,
	Skill = 71,
	CollectingChangeAbility = 72,
	CombatPower = 73,
}

public sealed record ChatMessage(string Text, string Name, string ChatName, string Extra, short WorldId, GameMessageCategoryType ChannelType, ulong From, long ReceivedTime, int Language)
{
	/// <summary>系统消息</summary>
	public bool System => (int)ChannelType > 10 || Text.Contains("party-chatrecruit");
}

public sealed record ChatHistory(nint Address, string Name, int Type, int BufferBottom, int BufferTop, short NotReadCount, int TabOrder, bool[] SearchFilter, byte[] ChatChannelOptionRaw, IReadOnlyList<ChatMessage> Messages);

public sealed record ChatHistoryLayout(
	int ChatHistoryListOffset,
	int MaxMessageCapacity,
	int ChatMessageSize,
	int ChannelOptionCount,
	bool MessageUsesFString,
	int MsgWorldIdOffset)
{
	public const int ChannelOptionEntrySize = 16;

	/// <summary>Current UE4 BNSR layout (112-byte FString ChatMessage x 600, 74 channel options).</summary>
	public static ChatHistoryLayout BnsrUe4 { get; } = new(
		ChatHistoryListOffset: 1752,
		MaxMessageCapacity: 600,
		ChatMessageSize: 0x70,
		ChannelOptionCount: Enum.GetValues<GameMessageCategoryType>().Length,
		MessageUsesFString: true,
		MsgWorldIdOffset: 0x40);

	/// <summary>Legacy layout (160-byte std::wstring ChatMessage x 300, 70 channel options).</summary>
	public static ChatHistoryLayout Legacy { get; } = new(
		ChatHistoryListOffset: 1752,
		MaxMessageCapacity: 300,
		ChatMessageSize: 0xA0,
		ChannelOptionCount: 70,
		MessageUsesFString: false,
		MsgWorldIdOffset: 0x80);

	public int MessagesArrayBytes => MaxMessageCapacity * ChatMessageSize;
	public int OffsetBufferBottom => MessagesArrayBytes;
	public int OffsetBufferTop => OffsetBufferBottom + 4;
	public int OffsetType => OffsetBufferBottom + 8;
	public int OffsetChatChannelOption => OffsetBufferBottom + 16;
	public int ChatChannelOptionBytes => ChannelOptionCount * ChannelOptionEntrySize;
	public int OffsetName => OffsetChatChannelOption + ChatChannelOptionBytes;
	public int OffsetSearchFilter => OffsetName + 32;
	public int OffsetNotReadCount => AlignUp(OffsetSearchFilter + ChannelOptionCount, 2);
	public int OffsetTabOrder => AlignUp(OffsetNotReadCount + 2, 4);
	public int StructSize => OffsetTabOrder + 4;

	public int MsgTextOffset => 0;
	public int MsgNameOffset => MessageUsesFString ? 0x10 : 0x20;
	public int MsgChatNameOffset => MessageUsesFString ? 0x20 : 0x40;
	public int MsgExtraOffset => MessageUsesFString ? 0x30 : 0x60;
	public int MsgChannelTypeOffset => MsgWorldIdOffset + 4;
	public int MsgFromOffset => MsgWorldIdOffset + 8;
	public int MsgReceivedTimeOffset => MsgWorldIdOffset + 16;
	public int MsgLanguageOffset => MsgWorldIdOffset + 24;

	private static int AlignUp(int value, int alignment) => (value + alignment - 1) & ~(alignment - 1);
}

public static class ChatHistoryReader
{
	private const int MaxChatHistoryTabs = 64;
	private const ulong MaxStringChars = 65536;
	private const ulong MsvcWStringSmallCapacity = 7; // _BUF_SIZE (8) - 1

	public static IReadOnlyList<ChatHistory> ReadChatHistoryList(IMemoryReader reader, nint worldAddress, ChatHistoryLayout? layout = null)
	{
		ArgumentNullException.ThrowIfNull(reader);
		if (worldAddress == 0) return [];

		layout ??= ChatHistoryLayout.BnsrUe4;
		nint vectorAddr = worldAddress + layout.ChatHistoryListOffset;
		nint beginPtr = reader.GetAddressAtAddress(vectorAddr);
		nint endPtr = reader.GetAddressAtAddress(vectorAddr + 0x8);
		if (beginPtr == 0 || endPtr <= beginPtr) return [];

		long byteLength = endPtr - beginPtr;
		if (byteLength % 8 != 0) return [];

		long count = byteLength / 8;
		if (count <= 0 || count > MaxChatHistoryTabs) return [];

		byte[] ptrTable = reader.GetByteArrayAtAddress(beginPtr, (int)byteLength);
		List<ChatHistory> result = new((int)count);
		for (int i = 0; i < count; i++)
		{
			nint historyPtr = (nint)BinaryPrimitives.ReadInt64LittleEndian(ptrTable.AsSpan(i * 8, 8));
			if (!IsLikelyUserPtr(historyPtr)) continue;

			ChatHistory? history = ReadChatHistory(reader, historyPtr, layout);
			if (history is not null)
			{
				result.Add(history);
			}
		}
		return result;
	}

	/// <summary>
	/// Attempts to auto-detect <see cref="ChatHistoryLayout.ChannelOptionCount"/> (e.g. after a game patch adds chat channels)
	/// by locating the <c>std::wstring _name</c> field following <c>_chatChannelOption</c>.
	/// </summary>
	public static ChatHistoryLayout DetectLayout(IMemoryReader reader, nint worldAddress, ChatHistoryLayout? baseline = null)
	{
		baseline ??= ChatHistoryLayout.BnsrUe4;
		if (worldAddress == 0) return baseline;

		nint vectorAddr = worldAddress + baseline.ChatHistoryListOffset;
		nint beginPtr = reader.GetAddressAtAddress(vectorAddr);
		nint endPtr = reader.GetAddressAtAddress(vectorAddr + 0x8);
		if (beginPtr == 0 || endPtr <= beginPtr || (endPtr - beginPtr) % 8 != 0) return baseline;

		int count = (int)Math.Min(MaxChatHistoryTabs, (endPtr - beginPtr) / 8);
		List<nint> validPtrs = new(count);
		for (int i = 0; i < count; i++)
		{
			nint historyPtr = reader.GetAddressAtAddress(beginPtr + i * 8);
			if (IsLikelyUserPtr(historyPtr)) validPtrs.Add(historyPtr);
		}

		// Pass 1: check baseline.OffsetName across all tabs before probing
		foreach (nint historyPtr in validPtrs)
		{
			string baselineName = ReadStdWString(reader, historyPtr + baseline.OffsetName);
			if (!string.IsNullOrWhiteSpace(baselineName)) return baseline;
		}

		// Pass 2: probe nearby channel counts (60..120) if baseline matched no tab
		const int minChannels = 60, maxChannels = 120;
		int probeStart = baseline.OffsetChatChannelOption + minChannels * ChatHistoryLayout.ChannelOptionEntrySize;
		int probeBytes = (maxChannels - minChannels) * ChatHistoryLayout.ChannelOptionEntrySize + 32;
		foreach (nint historyPtr in validPtrs)
		{
			byte[] buf = reader.GetByteArrayAtAddress(historyPtr + probeStart, probeBytes);
			for (int ch = minChannels; ch <= maxChannels; ch++)
			{
				int rel = (ch - minChannels) * ChatHistoryLayout.ChannelOptionEntrySize;
				string candidate = ReadStdWString(reader, buf.AsSpan(rel, 32));
				if (!string.IsNullOrWhiteSpace(candidate) && candidate.Length <= 24 && candidate.All(c => !char.IsControl(c)))
				{
					return baseline with { ChannelOptionCount = ch };
				}
			}
		}

		return baseline;
	}

	/// <summary>
	/// Reads a single <c>ChatHistory</c> instance from memory.
	/// </summary>
	public static ChatHistory? ReadChatHistory(IMemoryReader reader, nint address, ChatHistoryLayout? layout = null)
	{
		ArgumentNullException.ThrowIfNull(reader);
		if (address == 0) return null;

		layout ??= ChatHistoryLayout.BnsrUe4;
		int metaSize = layout.StructSize - layout.OffsetBufferBottom;
		byte[] meta = reader.GetByteArrayAtAddress(address + layout.OffsetBufferBottom, metaSize);
		if (meta.Length < metaSize) return null;

		int bufferBottom = BinaryPrimitives.ReadInt32LittleEndian(meta.AsSpan(0, 4));
		int bufferTop = BinaryPrimitives.ReadInt32LittleEndian(meta.AsSpan(layout.OffsetBufferTop - layout.OffsetBufferBottom, 4));
		int type = BinaryPrimitives.ReadInt32LittleEndian(meta.AsSpan(layout.OffsetType - layout.OffsetBufferBottom, 4));

		byte[] channelOptionRaw = meta.AsSpan(layout.OffsetChatChannelOption - layout.OffsetBufferBottom, layout.ChatChannelOptionBytes).ToArray();
		string name = ReadStdWString(reader, meta.AsSpan(layout.OffsetName - layout.OffsetBufferBottom, 32));

		bool[] searchFilter = new bool[layout.ChannelOptionCount];
		ReadOnlySpan<byte> filterBytes = meta.AsSpan(layout.OffsetSearchFilter - layout.OffsetBufferBottom, layout.ChannelOptionCount);
		for (int i = 0; i < layout.ChannelOptionCount; i++)
		{
			searchFilter[i] = filterBytes[i] != 0;
		}

		short notReadCount = BinaryPrimitives.ReadInt16LittleEndian(meta.AsSpan(layout.OffsetNotReadCount - layout.OffsetBufferBottom, 2));
		int tabOrder = BinaryPrimitives.ReadInt32LittleEndian(meta.AsSpan(layout.OffsetTabOrder - layout.OffsetBufferBottom, 4));

		List<ChatMessage> messages = ReadRingBufferMessages(reader, address, bufferBottom, bufferTop, layout);
		return new ChatHistory(address, name, type, bufferBottom, bufferTop, notReadCount, tabOrder, searchFilter, channelOptionRaw, messages);
	}

	public static string ReadFString(IMemoryReader reader, ReadOnlySpan<byte> fstringBytes)
	{
		if (fstringBytes.Length < 16) return string.Empty;

		nint dataPtr = (nint)BinaryPrimitives.ReadInt64LittleEndian(fstringBytes.Slice(0, 8));
		int num = BinaryPrimitives.ReadInt32LittleEndian(fstringBytes.Slice(8, 4));
		int max = BinaryPrimitives.ReadInt32LittleEndian(fstringBytes.Slice(12, 4));

		if (!IsLikelyUserPtr(dataPtr) || num <= 0 || (ulong)num > MaxStringChars || max < num) return string.Empty;

		byte[] heapBytes = reader.GetByteArrayAtAddress(dataPtr, num * 2);
		return DecodeUtf16(heapBytes);
	}

	public static string ReadStdWString(IMemoryReader reader, nint address)
	{
		ArgumentNullException.ThrowIfNull(reader);
		if (address == 0) return string.Empty;

		byte[] raw = reader.GetByteArrayAtAddress(address, 32);
		return ReadStdWString(reader, raw);
	}

	public static string ReadStdWString(IMemoryReader reader, ReadOnlySpan<byte> wstringBytes)
	{
		if (wstringBytes.Length < 32) return string.Empty;

		ulong size = BinaryPrimitives.ReadUInt64LittleEndian(wstringBytes.Slice(0x10, 8));
		ulong capacity = BinaryPrimitives.ReadUInt64LittleEndian(wstringBytes.Slice(0x18, 8));

		if (size == 0 || size > MaxStringChars || size > capacity) return string.Empty;

		int charCount = (int)size;
		int byteCount = charCount * 2;

		if (capacity <= MsvcWStringSmallCapacity)
		{
			if (charCount > (int)MsvcWStringSmallCapacity) return string.Empty;
			return DecodeUtf16(wstringBytes.Slice(0, byteCount));
		}

		nint heapPtr = (nint)BinaryPrimitives.ReadInt64LittleEndian(wstringBytes.Slice(0, 8));
		if (!IsLikelyUserPtr(heapPtr)) return string.Empty;

		byte[] heapBytes = reader.GetByteArrayAtAddress(heapPtr, byteCount);
		return DecodeUtf16(heapBytes);
	}

	private static List<ChatMessage> ReadRingBufferMessages(IMemoryReader reader, nint historyAddress, int bottom, int top, ChatHistoryLayout layout)
	{
		if (bottom < 0 || top < 0 || bottom >= layout.MaxMessageCapacity || top >= layout.MaxMessageCapacity) return [];
		if (top <= bottom)
		{
			int count = bottom - top + 1;
			List<ChatMessage> messages = new(count);
			ReadContiguousSlots(reader, historyAddress, top, count, layout, messages);
			return messages;
		}

		// Wrapped ring buffer: top..MaxMessageCapacity-1 followed by 0..bottom
		int tailCount = layout.MaxMessageCapacity - top;
		int headCount = bottom + 1;
		List<ChatMessage> wrapped = new(tailCount + headCount);
		ReadContiguousSlots(reader, historyAddress, top, tailCount, layout, wrapped);
		ReadContiguousSlots(reader, historyAddress, 0, headCount, layout, wrapped);
		return wrapped;
	}

	private static void ReadContiguousSlots(IMemoryReader reader, nint historyAddress, int startSlot, int count, ChatHistoryLayout layout, List<ChatMessage> target)
	{
		if (count <= 0) return;

		int stride = layout.ChatMessageSize;
		byte[] raw = reader.GetByteArrayAtAddress(historyAddress + startSlot * stride, count * stride);
		if (raw.Length < count * stride) return;

		for (int i = 0; i < count; i++)
		{
			ReadOnlySpan<byte> slot = raw.AsSpan(i * stride, stride);
			ChatMessage msg = ParseChatMessage(reader, slot, layout);
			if (string.IsNullOrEmpty(msg.Text) && msg.ReceivedTime == 0) continue;
			target.Add(msg);
		}
	}

	private static ChatMessage ParseChatMessage(IMemoryReader reader, ReadOnlySpan<byte> raw, ChatHistoryLayout layout)
	{
		string text = ReadMessageString(reader, raw, layout.MsgTextOffset, layout.MessageUsesFString);
		string name = ReadMessageString(reader, raw, layout.MsgNameOffset, layout.MessageUsesFString);
		string chatName = ReadMessageString(reader, raw, layout.MsgChatNameOffset, layout.MessageUsesFString);
		string extra = ReadMessageString(reader, raw, layout.MsgExtraOffset, layout.MessageUsesFString);
		short worldId = BinaryPrimitives.ReadInt16LittleEndian(raw.Slice(layout.MsgWorldIdOffset, 2));
		GameMessageCategoryType channelType = (GameMessageCategoryType)BinaryPrimitives.ReadInt32LittleEndian(raw.Slice(layout.MsgChannelTypeOffset, 4));
		ulong from = BinaryPrimitives.ReadUInt64LittleEndian(raw.Slice(layout.MsgFromOffset, 8));
		long receivedTime = BinaryPrimitives.ReadInt64LittleEndian(raw.Slice(layout.MsgReceivedTimeOffset, 8));
		int language = BinaryPrimitives.ReadInt32LittleEndian(raw.Slice(layout.MsgLanguageOffset, 4));

		return new ChatMessage(text, name, chatName, extra, worldId, channelType, from, receivedTime, language);
	}

	private static string ReadMessageString(IMemoryReader reader, ReadOnlySpan<byte> raw, int offset, bool isFString)
	{
		return isFString
			? ReadFString(reader, raw.Slice(offset, 16))
			: ReadStdWString(reader, raw.Slice(offset, 32));
	}

	private static bool IsLikelyUserPtr(nint value)
	{
		long addr = value;
		return addr > 0x10000 && addr < 0x00007FFFFFFFFFFF;
	}

	private static string DecodeUtf16(ReadOnlySpan<byte> bytes)
	{
		string text = Encoding.Unicode.GetString(bytes);
		int nullIndex = text.IndexOf('\0');
		return nullIndex >= 0 ? text[..nullIndex] : text;
	}
}
