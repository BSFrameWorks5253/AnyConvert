using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → OGV.</summary>
public sealed class CavsToOgvLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to OGV";
}
