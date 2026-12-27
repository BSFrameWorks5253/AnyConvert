using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → OGG.</summary>
public sealed class FlcToOggLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to OGG";
}
