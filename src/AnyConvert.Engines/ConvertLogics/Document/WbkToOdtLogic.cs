using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → ODT.</summary>
public sealed class WbkToOdtLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to ODT";
}
