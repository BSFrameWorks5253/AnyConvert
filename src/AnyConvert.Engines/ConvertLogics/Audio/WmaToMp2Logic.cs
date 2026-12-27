using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → MP2.</summary>
public sealed class WmaToMp2Logic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to MP2";
}
