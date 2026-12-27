using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MXF.</summary>
public sealed class MovToMxfLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MXF";
}
