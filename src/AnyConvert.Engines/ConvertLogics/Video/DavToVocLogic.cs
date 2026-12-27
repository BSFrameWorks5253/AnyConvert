using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → VOC.</summary>
public sealed class DavToVocLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to VOC";
}
