using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MPEG.</summary>
public sealed class SwfToMpgLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MPEG";
}
