using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → WMV.</summary>
public sealed class IfoToWmvLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to WMV";
}
