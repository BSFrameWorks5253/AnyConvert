using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → CAF.</summary>
public sealed class WebmToCafLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to CAF";
}
