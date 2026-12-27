using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MSG → DOCM.</summary>
public sealed class MsgToDocmLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MSG to DOCM";
}
