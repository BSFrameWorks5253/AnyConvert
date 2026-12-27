using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PS → SVGZ.</summary>
public sealed class PsToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PS to SVGZ";
}
