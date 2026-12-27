using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → MP2.</summary>
public sealed class M4rToMp2Logic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to MP2";
}
