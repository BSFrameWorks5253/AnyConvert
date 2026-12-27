using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → SVGZ.</summary>
public sealed class VsdToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to SVGZ";
}
