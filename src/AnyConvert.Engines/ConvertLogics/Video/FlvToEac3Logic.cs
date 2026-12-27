using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → E-AC3.</summary>
public sealed class FlvToEac3Logic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to E-AC3";
}
