using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → MP2.</summary>
public sealed class Aup4ToMp2Logic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to MP2";
}
