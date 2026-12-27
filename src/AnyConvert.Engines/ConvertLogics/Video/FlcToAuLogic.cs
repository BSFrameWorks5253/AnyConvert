using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → AU.</summary>
public sealed class FlcToAuLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to AU";
}
