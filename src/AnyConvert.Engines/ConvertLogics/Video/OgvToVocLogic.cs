using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → VOC.</summary>
public sealed class OgvToVocLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to VOC";
}
