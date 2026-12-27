using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EMF → SVGZ.</summary>
public sealed class EmfToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "emf";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EMF to SVGZ";
}
