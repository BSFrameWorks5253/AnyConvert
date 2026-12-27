using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → WEBM.</summary>
public sealed class IfoToWebmLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to WEBM";
}
