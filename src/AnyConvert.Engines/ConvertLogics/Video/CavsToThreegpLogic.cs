using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → 3GP.</summary>
public sealed class CavsToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to 3GP";
}
