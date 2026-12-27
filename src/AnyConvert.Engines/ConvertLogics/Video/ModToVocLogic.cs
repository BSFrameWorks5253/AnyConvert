using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → VOC.</summary>
public sealed class ModToVocLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to VOC";
}
