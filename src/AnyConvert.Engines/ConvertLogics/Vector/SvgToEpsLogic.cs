using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → EPS.</summary>
public sealed class SvgToEpsLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to EPS";
}
