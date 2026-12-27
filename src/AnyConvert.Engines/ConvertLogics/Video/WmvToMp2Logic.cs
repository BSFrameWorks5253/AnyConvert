using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MP2.</summary>
public sealed class WmvToMp2Logic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MP2";
}
