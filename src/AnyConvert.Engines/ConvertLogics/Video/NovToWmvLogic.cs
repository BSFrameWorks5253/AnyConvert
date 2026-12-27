using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → WMV.</summary>
public sealed class NovToWmvLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to WMV";
}
