using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → EMF.</summary>
public sealed class SvgToEmfLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to EMF";
}
