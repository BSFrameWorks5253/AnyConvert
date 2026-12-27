using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → FLV.</summary>
public sealed class WmvToFlvLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to FLV";
}
