using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for EML → OTT.</summary>
public sealed class EmlToOttLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "EML to OTT";
}
