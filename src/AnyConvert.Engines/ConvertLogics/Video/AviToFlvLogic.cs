using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → FLV.</summary>
public sealed class AviToFlvLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to FLV";
}
