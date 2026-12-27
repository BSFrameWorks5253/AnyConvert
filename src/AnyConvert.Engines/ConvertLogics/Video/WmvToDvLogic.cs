using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → DV.</summary>
public sealed class WmvToDvLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to DV";
}
