using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → OGG.</summary>
public sealed class CavsToOggLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to OGG";
}
