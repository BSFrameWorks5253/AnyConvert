using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → FLAC.</summary>
public sealed class DtsToFlacLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to FLAC";
}
