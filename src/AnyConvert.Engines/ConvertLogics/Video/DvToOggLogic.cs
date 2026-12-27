using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → OGG.</summary>
public sealed class DvToOggLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to OGG";
}
