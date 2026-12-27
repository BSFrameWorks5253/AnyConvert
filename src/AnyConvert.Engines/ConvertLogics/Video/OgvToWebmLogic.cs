using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → WEBM.</summary>
public sealed class OgvToWebmLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to WEBM";
}
