using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → VOB.</summary>
public sealed class MpgToVobLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to VOB";
}
