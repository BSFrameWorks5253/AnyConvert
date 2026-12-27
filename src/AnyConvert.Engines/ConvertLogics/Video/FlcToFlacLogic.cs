using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → FLAC.</summary>
public sealed class FlcToFlacLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to FLAC";
}
