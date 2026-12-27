using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → FLAC.</summary>
public sealed class OgvToFlacLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to FLAC";
}
