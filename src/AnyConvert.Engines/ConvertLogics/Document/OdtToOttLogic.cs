using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ODT → OTT.</summary>
public sealed class OdtToOttLogic : ConversionPairLogicBase
{
    public override string From => "odt";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ODT to OTT";
}
