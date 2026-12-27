using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → WEBM.</summary>
public sealed class FlcToWebmLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to WEBM";
}
