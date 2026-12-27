using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → 3GP.</summary>
public sealed class VobToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to 3GP";
}
