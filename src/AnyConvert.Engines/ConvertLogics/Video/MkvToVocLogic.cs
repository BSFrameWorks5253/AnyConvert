using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → VOC.</summary>
public sealed class MkvToVocLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to VOC";
}
