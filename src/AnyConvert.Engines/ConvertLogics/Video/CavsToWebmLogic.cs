using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → WEBM.</summary>
public sealed class CavsToWebmLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to WEBM";
}
