using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → FLAC.</summary>
public sealed class NovToFlacLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to FLAC";
}
