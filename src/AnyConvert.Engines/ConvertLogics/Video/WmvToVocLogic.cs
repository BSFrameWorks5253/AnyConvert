using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → VOC.</summary>
public sealed class WmvToVocLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to VOC";
}
