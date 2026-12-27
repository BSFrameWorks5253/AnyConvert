using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → FLAC.</summary>
public sealed class DvToFlacLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to FLAC";
}
