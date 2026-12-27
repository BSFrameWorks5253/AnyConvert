using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → OGV.</summary>
public sealed class WmvToOgvLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to OGV";
}
