using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → WMA.</summary>
public sealed class CavsToWmaLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to WMA";
}
