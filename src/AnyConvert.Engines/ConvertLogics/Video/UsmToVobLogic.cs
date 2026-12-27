using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → VOB.</summary>
public sealed class UsmToVobLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to VOB";
}
