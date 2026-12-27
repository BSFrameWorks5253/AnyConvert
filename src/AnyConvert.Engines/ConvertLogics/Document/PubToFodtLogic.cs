using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → FODT.</summary>
public sealed class PubToFodtLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to FODT";
}
