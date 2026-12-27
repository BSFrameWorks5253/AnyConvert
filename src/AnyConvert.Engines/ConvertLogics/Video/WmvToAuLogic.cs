using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → AU.</summary>
public sealed class WmvToAuLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to AU";
}
