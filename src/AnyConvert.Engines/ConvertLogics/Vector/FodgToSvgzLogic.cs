using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → SVGZ.</summary>
public sealed class FodgToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to SVGZ";
}
