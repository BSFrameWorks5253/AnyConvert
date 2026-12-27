using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → FLAC.</summary>
public sealed class AviToFlacLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to FLAC";
}
