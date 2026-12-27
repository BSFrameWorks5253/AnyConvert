using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → NUT.</summary>
public sealed class VobToNutLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to NUT";
}
