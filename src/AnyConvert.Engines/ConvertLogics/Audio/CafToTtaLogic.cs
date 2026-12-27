using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → TTA.</summary>
public sealed class CafToTtaLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to TTA";
}
