using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → NUT.</summary>
public sealed class CavsToNutLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to NUT";
}
