using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → MP2.</summary>
public sealed class AmrToMp2Logic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to MP2";
}
