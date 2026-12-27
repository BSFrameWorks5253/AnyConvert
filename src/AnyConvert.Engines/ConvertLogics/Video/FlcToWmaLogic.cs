using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → WMA.</summary>
public sealed class FlcToWmaLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to WMA";
}
