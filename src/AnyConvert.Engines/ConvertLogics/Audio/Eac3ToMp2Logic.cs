using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → MP2.</summary>
public sealed class Eac3ToMp2Logic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to MP2";
}
