using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → AC3.</summary>
public sealed class Eac3ToAc3Logic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to AC3";
}
