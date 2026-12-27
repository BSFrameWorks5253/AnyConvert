using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MPEG.</summary>
public sealed class WmvToMpgLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MPEG";
}
