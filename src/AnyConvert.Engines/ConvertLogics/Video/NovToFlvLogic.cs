using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → FLV.</summary>
public sealed class NovToFlvLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to FLV";
}
