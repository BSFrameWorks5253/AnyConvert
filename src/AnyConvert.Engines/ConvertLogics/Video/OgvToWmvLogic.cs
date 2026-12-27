using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → WMV.</summary>
public sealed class OgvToWmvLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to WMV";
}
