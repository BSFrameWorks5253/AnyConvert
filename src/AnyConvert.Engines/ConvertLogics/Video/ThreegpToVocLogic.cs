using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → VOC.</summary>
public sealed class ThreegpToVocLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to VOC";
}
