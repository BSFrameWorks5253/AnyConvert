using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → DOCM.</summary>
public sealed class WbkToDocmLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to DOCM";
}
