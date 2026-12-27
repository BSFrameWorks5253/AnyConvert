using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → M4V.</summary>
public sealed class WebmToM4vLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to M4V";
}
