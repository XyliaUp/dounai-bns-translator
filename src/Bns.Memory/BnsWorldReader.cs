namespace Bns.Memory;

/// <summary>
/// Locates the BNSR.exe <c>World</c> instance in process memory and reads its <c>_chatHistoryList</c>.
/// </summary>
public sealed class BnsWorldReader : IDisposable
{
    public const string DefaultModuleName = "BNSR.exe";
    public const string WorldClientPattern = "48 8b 05 ???????? 8B EA 48 8B F1 48 85 C0 0F";
    public const int ClientToWorldOffset = 0xA8;

    private readonly MemoryEditor _editor;
    private readonly bool _ownsEditor;
    private nint _clientPtr;
    private ChatHistoryLayout? _resolvedLayout;

    public BnsWorldReader(int processId, ChatHistoryLayout? layout = null)
        : this(new MemoryEditor(processId), ownsEditor: true, layout)
    {
    }

    public BnsWorldReader(MemoryEditor editor, bool ownsEditor = false, ChatHistoryLayout? layout = null)
    {
        ArgumentNullException.ThrowIfNull(editor);
        _editor = editor;
        _ownsEditor = ownsEditor;
        _resolvedLayout = layout;
    }

    public MemoryEditor Editor => _editor;

    public ChatHistoryLayout Layout => _resolvedLayout ?? ChatHistoryLayout.BnsrUe4;

    public bool HasExited => _editor.HasExited;

    public void Reset()
    {
        _clientPtr = 0;
        _resolvedLayout = null;
    }

    public nint GetWorldAddress(string moduleName = DefaultModuleName)
    {
        if (_clientPtr == 0)
        {
            nint patternAddress = _editor.GetAddressForPatternInModuleWithWildcards(moduleName, WorldClientPattern);
            if (patternAddress == 0) return 0;

            int relativeOffset = BitConverter.ToInt32(_editor.GetByteArrayAtAddress(patternAddress + 3, 4), 0);
            _clientPtr = HexHelper.CalculateTarget(patternAddress, relativeOffset, 7);
        }

        nint clientAddress = _editor.GetAddressAtAddress(_clientPtr);
        if (clientAddress == 0) return 0;

        return _editor.GetAddressAtAddress(clientAddress + ClientToWorldOffset);
    }

    public IReadOnlyList<ChatHistory> ReadChatHistoryList(string moduleName = DefaultModuleName)
    {
        nint worldAddress = GetWorldAddress(moduleName);
        if (worldAddress == 0) return [];

        _resolvedLayout ??= ChatHistoryReader.DetectLayout(_editor, worldAddress);
        return ChatHistoryReader.ReadChatHistoryList(_editor, worldAddress, _resolvedLayout);
    }

    public void Dispose()
    {
        _clientPtr = 0;
        if (_ownsEditor)
        {
            _editor.Dispose();
        }
    }
}
