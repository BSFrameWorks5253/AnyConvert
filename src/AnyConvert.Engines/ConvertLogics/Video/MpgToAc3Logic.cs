using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → AC3.</summary>
public sealed class MpgToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to AC3";
}
