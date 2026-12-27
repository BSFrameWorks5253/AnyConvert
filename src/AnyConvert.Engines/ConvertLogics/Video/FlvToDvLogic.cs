using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → DV.</summary>
public sealed class FlvToDvLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to DV";
}
