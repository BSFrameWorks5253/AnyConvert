using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → WMA.</summary>
public sealed class VocToWmaLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to WMA";
}
