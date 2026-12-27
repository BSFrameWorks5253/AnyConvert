using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → FLAC.</summary>
public sealed class UsmToFlacLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to FLAC";
}
