using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → EML.</summary>
public sealed class WbkToEmlLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to EML";
}
