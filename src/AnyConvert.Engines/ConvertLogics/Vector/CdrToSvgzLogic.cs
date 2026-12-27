using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → SVGZ.</summary>
public sealed class CdrToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to SVGZ";
}
