using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → MP2.</summary>
public sealed class W64ToMp2Logic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to MP2";
}
