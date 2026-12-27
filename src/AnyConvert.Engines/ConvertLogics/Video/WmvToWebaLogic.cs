using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → WEBA.</summary>
public sealed class WmvToWebaLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to WEBA";
}
