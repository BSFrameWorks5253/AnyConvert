using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → AIFF.</summary>
public sealed class IfoToAiffLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to AIFF";
}
