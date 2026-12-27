using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → WMV.</summary>
public sealed class FlcToWmvLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to WMV";
}
