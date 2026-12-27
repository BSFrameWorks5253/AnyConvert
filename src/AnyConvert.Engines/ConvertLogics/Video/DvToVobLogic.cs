using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → VOB.</summary>
public sealed class DvToVobLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to VOB";
}
