using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for EML → ODT.</summary>
public sealed class EmlToOdtLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "EML to ODT";
}
