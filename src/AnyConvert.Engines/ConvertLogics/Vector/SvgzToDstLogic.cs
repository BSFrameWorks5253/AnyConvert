using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVGZ → DST.</summary>
public sealed class SvgzToDstLogic : ConversionPairLogicBase
{
    public override string From => "svgz";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVGZ to DST";
}
