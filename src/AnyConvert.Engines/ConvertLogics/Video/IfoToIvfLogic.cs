using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → IVF.</summary>
public sealed class IfoToIvfLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to IVF";
}
