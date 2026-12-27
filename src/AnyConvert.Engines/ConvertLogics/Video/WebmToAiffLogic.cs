using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → AIFF.</summary>
public sealed class WebmToAiffLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to AIFF";
}
