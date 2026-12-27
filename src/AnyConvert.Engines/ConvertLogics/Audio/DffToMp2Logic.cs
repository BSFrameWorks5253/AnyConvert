using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → MP2.</summary>
public sealed class DffToMp2Logic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to MP2";
}
