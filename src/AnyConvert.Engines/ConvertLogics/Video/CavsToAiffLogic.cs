using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → AIFF.</summary>
public sealed class CavsToAiffLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to AIFF";
}
