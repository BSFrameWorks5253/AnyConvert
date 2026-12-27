using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → FLAC.</summary>
public sealed class TakToFlacLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to FLAC";
}
