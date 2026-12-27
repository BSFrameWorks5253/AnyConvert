using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → FLV.</summary>
public sealed class NutToFlvLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to FLV";
}
