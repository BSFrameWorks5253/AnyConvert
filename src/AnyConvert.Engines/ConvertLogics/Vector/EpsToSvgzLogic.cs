using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EPS → SVGZ.</summary>
public sealed class EpsToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EPS to SVGZ";
}
