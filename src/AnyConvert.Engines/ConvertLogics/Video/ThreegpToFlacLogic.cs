using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → FLAC.</summary>
public sealed class ThreegpToFlacLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to FLAC";
}
