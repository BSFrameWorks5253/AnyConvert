using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for FODT → OTT.</summary>
public sealed class FodtToOttLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "FODT to OTT";
}
