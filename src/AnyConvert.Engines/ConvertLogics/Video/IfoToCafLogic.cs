using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → CAF.</summary>
public sealed class IfoToCafLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to CAF";
}
