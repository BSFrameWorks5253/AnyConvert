using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVGZ → EMF.</summary>
public sealed class SvgzToEmfLogic : ConversionPairLogicBase
{
    public override string From => "svgz";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVGZ to EMF";
}
