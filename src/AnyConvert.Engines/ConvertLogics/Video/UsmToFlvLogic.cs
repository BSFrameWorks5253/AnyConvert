using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → FLV.</summary>
public sealed class UsmToFlvLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to FLV";
}
