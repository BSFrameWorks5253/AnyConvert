using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → TTA.</summary>
public sealed class AacToTtaLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to TTA";
}
