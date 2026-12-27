using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → FLAC.</summary>
public sealed class WtvToFlacLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to FLAC";
}
