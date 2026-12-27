using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → WEBM.</summary>
public sealed class UsmToWebmLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to WEBM";
}
