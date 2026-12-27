using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → SVGZ.</summary>
public sealed class CgmToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to SVGZ";
}
