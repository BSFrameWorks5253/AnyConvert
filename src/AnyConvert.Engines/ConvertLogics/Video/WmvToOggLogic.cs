using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → OGG.</summary>
public sealed class WmvToOggLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to OGG";
}
