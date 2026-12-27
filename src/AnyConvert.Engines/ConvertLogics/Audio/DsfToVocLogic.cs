using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → VOC.</summary>
public sealed class DsfToVocLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to VOC";
}
