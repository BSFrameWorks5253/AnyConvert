using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → AVI.</summary>
public sealed class WebmToAviLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to AVI";
}
