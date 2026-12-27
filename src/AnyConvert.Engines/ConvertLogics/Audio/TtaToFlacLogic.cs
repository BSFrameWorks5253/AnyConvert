using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → FLAC.</summary>
public sealed class TtaToFlacLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to FLAC";
}
