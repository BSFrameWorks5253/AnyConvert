using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EPS → SVG.</summary>
public sealed class EpsToSvgLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EPS to SVG";
}
