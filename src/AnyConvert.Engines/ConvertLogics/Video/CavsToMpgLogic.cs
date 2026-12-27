using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MPEG.</summary>
public sealed class CavsToMpgLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MPEG";
}
