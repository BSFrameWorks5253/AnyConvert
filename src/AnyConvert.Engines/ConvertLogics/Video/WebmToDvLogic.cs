using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → DV.</summary>
public sealed class WebmToDvLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to DV";
}
