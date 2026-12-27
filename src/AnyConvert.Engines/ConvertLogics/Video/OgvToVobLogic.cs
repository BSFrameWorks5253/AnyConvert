using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → VOB.</summary>
public sealed class OgvToVobLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to VOB";
}
