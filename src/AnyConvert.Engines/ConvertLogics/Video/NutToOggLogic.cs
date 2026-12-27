using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → OGG.</summary>
public sealed class NutToOggLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to OGG";
}
