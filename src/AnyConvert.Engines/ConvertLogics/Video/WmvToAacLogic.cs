using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → AAC.</summary>
public sealed class WmvToAacLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to AAC";
}
