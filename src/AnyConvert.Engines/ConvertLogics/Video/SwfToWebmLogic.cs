using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → WEBM.</summary>
public sealed class SwfToWebmLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to WEBM";
}
