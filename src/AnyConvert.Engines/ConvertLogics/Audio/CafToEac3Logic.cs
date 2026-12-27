using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → E-AC3.</summary>
public sealed class CafToEac3Logic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to E-AC3";
}
