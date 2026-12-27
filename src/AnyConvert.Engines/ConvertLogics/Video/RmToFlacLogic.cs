using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → FLAC.</summary>
public sealed class RmToFlacLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to FLAC";
}
