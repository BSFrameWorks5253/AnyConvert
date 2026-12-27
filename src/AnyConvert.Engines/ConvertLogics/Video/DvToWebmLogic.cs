using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → WEBM.</summary>
public sealed class DvToWebmLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to WEBM";
}
