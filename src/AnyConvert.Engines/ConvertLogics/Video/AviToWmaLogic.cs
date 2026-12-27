using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → WMA.</summary>
public sealed class AviToWmaLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to WMA";
}
