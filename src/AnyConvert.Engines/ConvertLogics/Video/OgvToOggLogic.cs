using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → OGG.</summary>
public sealed class OgvToOggLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to OGG";
}
