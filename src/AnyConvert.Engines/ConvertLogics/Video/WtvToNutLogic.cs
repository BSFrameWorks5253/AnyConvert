using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → NUT.</summary>
public sealed class WtvToNutLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to NUT";
}
