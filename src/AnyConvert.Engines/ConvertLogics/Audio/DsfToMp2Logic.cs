using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → MP2.</summary>
public sealed class DsfToMp2Logic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to MP2";
}
