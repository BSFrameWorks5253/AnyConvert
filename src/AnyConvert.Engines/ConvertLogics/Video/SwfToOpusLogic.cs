using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → OPUS.</summary>
public sealed class SwfToOpusLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to OPUS";
}
