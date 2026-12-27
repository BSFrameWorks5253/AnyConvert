using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → 3G2.</summary>
public sealed class SwfToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to 3G2";
}
