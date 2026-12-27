using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → OGV.</summary>
public sealed class UsmToOgvLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to OGV";
}
