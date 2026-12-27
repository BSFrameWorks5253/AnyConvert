using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EMF → SVG.</summary>
public sealed class EmfToSvgLogic : ConversionPairLogicBase
{
    public override string From => "emf";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EMF to SVG";
}
