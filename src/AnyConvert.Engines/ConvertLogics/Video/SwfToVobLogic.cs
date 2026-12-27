using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → VOB.</summary>
public sealed class SwfToVobLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to VOB";
}
