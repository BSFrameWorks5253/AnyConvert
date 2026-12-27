using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → M4B.</summary>
public sealed class SwfToM4bLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to M4B";
}
