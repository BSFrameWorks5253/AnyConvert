using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → WEBM.</summary>
public sealed class NutToWebmLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to WEBM";
}
