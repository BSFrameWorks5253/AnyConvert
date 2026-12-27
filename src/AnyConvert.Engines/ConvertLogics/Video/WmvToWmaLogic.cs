using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → WMA.</summary>
public sealed class WmvToWmaLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to WMA";
}
