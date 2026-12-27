using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → AC3.</summary>
public sealed class OgvToAc3Logic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to AC3";
}
