using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → WMV.</summary>
public sealed class WtvToWmvLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to WMV";
}
