using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → AU.</summary>
public sealed class SwfToAuLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to AU";
}
