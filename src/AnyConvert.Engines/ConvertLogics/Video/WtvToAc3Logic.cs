using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → AC3.</summary>
public sealed class WtvToAc3Logic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to AC3";
}
