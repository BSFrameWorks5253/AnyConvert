using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → ODT.</summary>
public sealed class OttToOdtLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to ODT";
}
