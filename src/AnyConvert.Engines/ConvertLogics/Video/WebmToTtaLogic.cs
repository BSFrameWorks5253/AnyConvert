using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → TTA.</summary>
public sealed class WebmToTtaLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to TTA";
}
