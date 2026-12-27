using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → VOC.</summary>
public sealed class WmaToVocLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to VOC";
}
