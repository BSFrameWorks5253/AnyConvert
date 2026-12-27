using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → MP2.</summary>
public sealed class WebaToMp2Logic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to MP2";
}
