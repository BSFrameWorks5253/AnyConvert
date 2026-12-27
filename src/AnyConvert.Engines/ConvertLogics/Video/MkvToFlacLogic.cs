using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → FLAC.</summary>
public sealed class MkvToFlacLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to FLAC";
}
