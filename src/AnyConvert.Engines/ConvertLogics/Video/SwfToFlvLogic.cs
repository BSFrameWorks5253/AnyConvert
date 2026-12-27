using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → FLV.</summary>
public sealed class SwfToFlvLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to FLV";
}
