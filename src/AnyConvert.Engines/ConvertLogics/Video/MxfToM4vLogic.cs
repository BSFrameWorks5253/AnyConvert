using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → M4V.</summary>
public sealed class MxfToM4vLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to M4V";
}
