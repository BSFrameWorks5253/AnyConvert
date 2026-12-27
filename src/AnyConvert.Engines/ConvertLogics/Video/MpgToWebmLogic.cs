using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → WEBM.</summary>
public sealed class MpgToWebmLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to WEBM";
}
