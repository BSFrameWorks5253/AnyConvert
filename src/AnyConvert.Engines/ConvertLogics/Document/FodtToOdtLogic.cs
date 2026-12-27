using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for FODT → ODT.</summary>
public sealed class FodtToOdtLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "FODT to ODT";
}
