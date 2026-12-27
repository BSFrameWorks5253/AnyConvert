using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MXF.</summary>
public sealed class SwfToMxfLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MXF";
}
