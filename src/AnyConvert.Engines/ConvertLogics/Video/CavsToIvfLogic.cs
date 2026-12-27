using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → IVF.</summary>
public sealed class CavsToIvfLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to IVF";
}
