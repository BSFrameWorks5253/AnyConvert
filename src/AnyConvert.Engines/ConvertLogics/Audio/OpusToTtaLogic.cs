using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → TTA.</summary>
public sealed class OpusToTtaLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to TTA";
}
