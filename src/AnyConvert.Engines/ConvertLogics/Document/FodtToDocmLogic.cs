using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for FODT → DOCM.</summary>
public sealed class FodtToDocmLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "FODT to DOCM";
}
