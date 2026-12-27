using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → AC3.</summary>
public sealed class WmvToAc3Logic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to AC3";
}
