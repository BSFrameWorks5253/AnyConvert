using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → FLV.</summary>
public sealed class WtvToFlvLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to FLV";
}
