using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → MP2.</summary>
public sealed class ApeToMp2Logic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to MP2";
}
