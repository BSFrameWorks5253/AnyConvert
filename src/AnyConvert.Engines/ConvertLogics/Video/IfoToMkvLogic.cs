using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → MKV.</summary>
public sealed class IfoToMkvLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to MKV";
}
