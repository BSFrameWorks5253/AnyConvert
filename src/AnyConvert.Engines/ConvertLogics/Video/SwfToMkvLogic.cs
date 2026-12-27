using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MKV.</summary>
public sealed class SwfToMkvLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MKV";
}
