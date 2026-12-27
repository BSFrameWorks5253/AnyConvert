using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → FLAC.</summary>
public sealed class CavsToFlacLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to FLAC";
}
