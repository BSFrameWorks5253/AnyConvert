using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → NUT.</summary>
public sealed class WebmToNutLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to NUT";
}
