using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → FLAC.</summary>
public sealed class MovToFlacLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to FLAC";
}
