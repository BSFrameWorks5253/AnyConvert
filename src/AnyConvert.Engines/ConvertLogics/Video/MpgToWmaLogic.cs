using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → WMA.</summary>
public sealed class MpgToWmaLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to WMA";
}
