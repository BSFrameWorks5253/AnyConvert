using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → OPUS.</summary>
public sealed class CafToOpusLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to OPUS";
}
