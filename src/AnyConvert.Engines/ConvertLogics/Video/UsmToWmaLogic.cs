using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → WMA.</summary>
public sealed class UsmToWmaLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to WMA";
}
