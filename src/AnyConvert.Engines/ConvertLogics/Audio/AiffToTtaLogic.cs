using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → TTA.</summary>
public sealed class AiffToTtaLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to TTA";
}
