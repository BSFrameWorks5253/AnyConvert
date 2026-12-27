using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → E-AC3.</summary>
public sealed class Mp2ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to E-AC3";
}
