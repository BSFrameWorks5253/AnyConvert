using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for DST → SVGZ.</summary>
public sealed class DstToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "dst";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "DST to SVGZ";
}
