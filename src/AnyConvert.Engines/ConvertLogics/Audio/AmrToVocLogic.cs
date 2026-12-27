using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → VOC.</summary>
public sealed class AmrToVocLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to VOC";
}
