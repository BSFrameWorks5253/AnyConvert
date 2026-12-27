using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → M4A.</summary>
public sealed class SwfToM4aLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to M4A";
}
