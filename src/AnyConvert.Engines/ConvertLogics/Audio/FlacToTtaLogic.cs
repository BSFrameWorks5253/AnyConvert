using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → TTA.</summary>
public sealed class FlacToTtaLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to TTA";
}
