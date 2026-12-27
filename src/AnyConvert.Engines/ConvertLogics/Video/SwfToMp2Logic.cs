using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MP2.</summary>
public sealed class SwfToMp2Logic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MP2";
}
