using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → WMA.</summary>
public sealed class WtvToWmaLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to WMA";
}
