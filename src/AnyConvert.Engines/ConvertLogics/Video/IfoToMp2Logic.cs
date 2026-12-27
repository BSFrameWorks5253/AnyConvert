using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → MP2.</summary>
public sealed class IfoToMp2Logic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to MP2";
}
