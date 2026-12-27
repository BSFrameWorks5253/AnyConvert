using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → VOB.</summary>
public sealed class WtvToVobLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to VOB";
}
