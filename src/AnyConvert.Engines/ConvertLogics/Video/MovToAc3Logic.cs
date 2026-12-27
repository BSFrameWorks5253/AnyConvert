using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → AC3.</summary>
public sealed class MovToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to AC3";
}
