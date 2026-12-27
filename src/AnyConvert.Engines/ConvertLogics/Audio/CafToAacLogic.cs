using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → AAC.</summary>
public sealed class CafToAacLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to AAC";
}
