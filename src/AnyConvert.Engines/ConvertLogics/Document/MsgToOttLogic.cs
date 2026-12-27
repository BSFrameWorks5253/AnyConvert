using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MSG → OTT.</summary>
public sealed class MsgToOttLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MSG to OTT";
}
