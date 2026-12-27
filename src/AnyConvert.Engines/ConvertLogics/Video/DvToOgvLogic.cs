using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → OGV.</summary>
public sealed class DvToOgvLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to OGV";
}
