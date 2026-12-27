using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → OGG.</summary>
public sealed class SwfToOggLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to OGG";
}
