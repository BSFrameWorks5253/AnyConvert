using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → VOC.</summary>
public sealed class QtaToVocLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to VOC";
}
