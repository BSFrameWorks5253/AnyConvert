using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → FLV.</summary>
public sealed class CavsToFlvLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to FLV";
}
