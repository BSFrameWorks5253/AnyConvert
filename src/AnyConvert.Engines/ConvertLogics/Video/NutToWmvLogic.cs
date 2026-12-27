using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → WMV.</summary>
public sealed class NutToWmvLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to WMV";
}
