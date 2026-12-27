using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PES → SVGZ.</summary>
public sealed class PesToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "pes";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PES to SVGZ";
}
