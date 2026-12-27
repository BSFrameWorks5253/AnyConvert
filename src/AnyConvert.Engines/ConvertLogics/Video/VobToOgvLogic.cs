using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → OGV.</summary>
public sealed class VobToOgvLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to OGV";
}
