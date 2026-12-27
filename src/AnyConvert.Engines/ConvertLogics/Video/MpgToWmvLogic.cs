using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → WMV.</summary>
public sealed class MpgToWmvLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to WMV";
}
