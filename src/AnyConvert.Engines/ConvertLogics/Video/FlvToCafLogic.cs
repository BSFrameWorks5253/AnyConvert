using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → CAF.</summary>
public sealed class FlvToCafLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to CAF";
}
