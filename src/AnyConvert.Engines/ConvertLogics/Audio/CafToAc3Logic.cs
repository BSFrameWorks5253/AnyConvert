using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → AC3.</summary>
public sealed class CafToAc3Logic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to AC3";
}
