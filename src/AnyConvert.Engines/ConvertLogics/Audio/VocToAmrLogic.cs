using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → AMR.</summary>
public sealed class VocToAmrLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to AMR";
}
