using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → VOB.</summary>
public sealed class FlcToVobLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to VOB";
}
