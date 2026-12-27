using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → WEBA.</summary>
public sealed class CavsToWebaLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to WEBA";
}
