using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → VOC.</summary>
public sealed class IvfToVocLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to VOC";
}
