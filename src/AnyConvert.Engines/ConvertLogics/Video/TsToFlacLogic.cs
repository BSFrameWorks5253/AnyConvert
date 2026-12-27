using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → FLAC.</summary>
public sealed class TsToFlacLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to FLAC";
}
