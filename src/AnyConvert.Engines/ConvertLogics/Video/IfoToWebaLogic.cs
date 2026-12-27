using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → WEBA.</summary>
public sealed class IfoToWebaLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to WEBA";
}
