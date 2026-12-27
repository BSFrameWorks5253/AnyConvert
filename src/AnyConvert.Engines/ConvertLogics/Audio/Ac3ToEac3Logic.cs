using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → E-AC3.</summary>
public sealed class Ac3ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to E-AC3";
}
