using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → OGV.</summary>
public sealed class NutToOgvLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to OGV";
}
