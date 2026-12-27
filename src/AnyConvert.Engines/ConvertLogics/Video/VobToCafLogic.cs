using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → CAF.</summary>
public sealed class VobToCafLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to CAF";
}
