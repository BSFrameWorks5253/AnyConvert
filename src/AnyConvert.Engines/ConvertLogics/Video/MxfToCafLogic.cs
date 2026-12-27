using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → CAF.</summary>
public sealed class MxfToCafLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to CAF";
}
