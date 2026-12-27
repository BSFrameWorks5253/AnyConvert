using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → DV.</summary>
public sealed class OgvToDvLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to DV";
}
