using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → IVF.</summary>
public sealed class WmvToIvfLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to IVF";
}
