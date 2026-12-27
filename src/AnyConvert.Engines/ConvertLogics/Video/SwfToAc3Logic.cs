using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → AC3.</summary>
public sealed class SwfToAc3Logic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to AC3";
}
