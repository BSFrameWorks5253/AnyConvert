using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → AAC.</summary>
public sealed class SwfToAacLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to AAC";
}
