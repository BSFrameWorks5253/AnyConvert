using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → E-AC3.</summary>
public sealed class IfoToEac3Logic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to E-AC3";
}
