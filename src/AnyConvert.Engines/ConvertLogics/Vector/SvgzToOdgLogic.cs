using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVGZ → ODG.</summary>
public sealed class SvgzToOdgLogic : ConversionPairLogicBase
{
    public override string From => "svgz";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVGZ to ODG";
}
