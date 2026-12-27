using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → AC3.</summary>
public sealed class AviToAc3Logic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to AC3";
}
