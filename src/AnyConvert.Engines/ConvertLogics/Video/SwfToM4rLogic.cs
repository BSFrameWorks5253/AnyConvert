using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → M4R.</summary>
public sealed class SwfToM4rLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to M4R";
}
