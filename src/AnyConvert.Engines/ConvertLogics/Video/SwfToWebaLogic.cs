using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → WEBA.</summary>
public sealed class SwfToWebaLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to WEBA";
}
