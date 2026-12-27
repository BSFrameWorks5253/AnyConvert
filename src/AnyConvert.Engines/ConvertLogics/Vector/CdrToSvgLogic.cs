using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → SVG.</summary>
public sealed class CdrToSvgLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to SVG";
}
