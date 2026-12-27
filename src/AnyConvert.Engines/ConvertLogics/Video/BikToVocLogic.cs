using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → VOC.</summary>
public sealed class BikToVocLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to VOC";
}
