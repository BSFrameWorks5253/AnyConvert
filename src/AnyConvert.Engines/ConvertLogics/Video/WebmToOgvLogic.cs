using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → OGV.</summary>
public sealed class WebmToOgvLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to OGV";
}
