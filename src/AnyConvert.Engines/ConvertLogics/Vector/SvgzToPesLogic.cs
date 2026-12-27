using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVGZ → PES.</summary>
public sealed class SvgzToPesLogic : ConversionPairLogicBase
{
    public override string From => "svgz";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVGZ to PES";
}
