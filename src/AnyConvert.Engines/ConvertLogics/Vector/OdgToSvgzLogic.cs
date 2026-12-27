using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → SVGZ.</summary>
public sealed class OdgToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to SVGZ";
}
