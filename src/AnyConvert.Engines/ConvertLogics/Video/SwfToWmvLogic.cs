using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → WMV.</summary>
public sealed class SwfToWmvLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to WMV";
}
