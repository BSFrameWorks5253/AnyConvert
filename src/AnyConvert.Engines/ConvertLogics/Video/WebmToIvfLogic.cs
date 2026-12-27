using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → IVF.</summary>
public sealed class WebmToIvfLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to IVF";
}
