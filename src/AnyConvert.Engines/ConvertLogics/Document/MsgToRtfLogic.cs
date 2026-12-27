using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MSG → RTF.</summary>
public sealed class MsgToRtfLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MSG to RTF";
}
