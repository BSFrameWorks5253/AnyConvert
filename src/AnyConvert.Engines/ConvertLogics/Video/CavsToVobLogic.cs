using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → VOB.</summary>
public sealed class CavsToVobLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to VOB";
}
