using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → FLAC.</summary>
public sealed class IfoToFlacLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to FLAC";
}
