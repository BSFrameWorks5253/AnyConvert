using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → E-AC3.</summary>
public sealed class SwfToEac3Logic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to E-AC3";
}
