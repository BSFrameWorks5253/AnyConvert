using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → OTT.</summary>
public sealed class WbkToOttLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to OTT";
}
