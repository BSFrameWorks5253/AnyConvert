using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → FLAC.</summary>
public sealed class MpgToFlacLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to FLAC";
}
