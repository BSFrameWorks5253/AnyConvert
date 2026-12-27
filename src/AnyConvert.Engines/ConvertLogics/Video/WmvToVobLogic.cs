using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → VOB.</summary>
public sealed class WmvToVobLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to VOB";
}
