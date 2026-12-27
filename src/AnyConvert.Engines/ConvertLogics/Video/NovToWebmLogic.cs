using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → WEBM.</summary>
public sealed class NovToWebmLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to WEBM";
}
