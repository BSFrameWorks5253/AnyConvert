using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → DV.</summary>
public sealed class FlcToDvLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to DV";
}
