using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → MP2.</summary>
public sealed class MkaToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to MP2";
}
