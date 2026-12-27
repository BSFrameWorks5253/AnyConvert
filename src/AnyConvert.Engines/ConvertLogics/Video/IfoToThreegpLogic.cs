using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → 3GP.</summary>
public sealed class IfoToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to 3GP";
}
