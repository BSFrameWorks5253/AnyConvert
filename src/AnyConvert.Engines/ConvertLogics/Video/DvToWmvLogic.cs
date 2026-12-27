using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → WMV.</summary>
public sealed class DvToWmvLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to WMV";
}
