using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → FLAC.</summary>
public sealed class NutToFlacLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to FLAC";
}
