using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → VOB.</summary>
public sealed class NutToVobLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to VOB";
}
