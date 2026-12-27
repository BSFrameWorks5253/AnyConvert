using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → E-AC3.</summary>
public sealed class MxfToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to E-AC3";
}
