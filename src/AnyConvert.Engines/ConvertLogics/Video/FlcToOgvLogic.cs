using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → OGV.</summary>
public sealed class FlcToOgvLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to OGV";
}
