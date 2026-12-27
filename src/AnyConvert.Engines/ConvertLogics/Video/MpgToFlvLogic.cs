using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → FLV.</summary>
public sealed class MpgToFlvLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to FLV";
}
