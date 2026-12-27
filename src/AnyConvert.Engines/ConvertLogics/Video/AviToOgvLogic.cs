using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → OGV.</summary>
public sealed class AviToOgvLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to OGV";
}
