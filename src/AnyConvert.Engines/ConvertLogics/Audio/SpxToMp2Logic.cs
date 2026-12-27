using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → MP2.</summary>
public sealed class SpxToMp2Logic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to MP2";
}
