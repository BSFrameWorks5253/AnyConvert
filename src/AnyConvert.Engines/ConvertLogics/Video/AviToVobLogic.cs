using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → VOB.</summary>
public sealed class AviToVobLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to VOB";
}
