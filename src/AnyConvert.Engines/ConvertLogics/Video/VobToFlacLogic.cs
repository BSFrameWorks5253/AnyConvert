using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → FLAC.</summary>
public sealed class VobToFlacLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to FLAC";
}
