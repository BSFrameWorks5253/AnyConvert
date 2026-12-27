using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → CAF.</summary>
public sealed class VocToCafLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to CAF";
}
