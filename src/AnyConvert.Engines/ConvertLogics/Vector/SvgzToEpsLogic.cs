using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVGZ → EPS.</summary>
public sealed class SvgzToEpsLogic : ConversionPairLogicBase
{
    public override string From => "svgz";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVGZ to EPS";
}
