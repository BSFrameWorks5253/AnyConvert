using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → VOC.</summary>
public sealed class WvToVocLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to VOC";
}
