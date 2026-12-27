using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → OGG.</summary>
public sealed class VocToOggLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to OGG";
}
