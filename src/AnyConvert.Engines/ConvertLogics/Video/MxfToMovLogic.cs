using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MOV.</summary>
public sealed class MxfToMovLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MOV";
}
