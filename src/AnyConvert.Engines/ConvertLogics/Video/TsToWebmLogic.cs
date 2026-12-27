using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → WEBM.</summary>
public sealed class TsToWebmLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to WEBM";
}
