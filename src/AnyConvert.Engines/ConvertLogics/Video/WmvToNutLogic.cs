using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → NUT.</summary>
public sealed class WmvToNutLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to NUT";
}
