using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → WMV.</summary>
public sealed class UsmToWmvLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to WMV";
}
