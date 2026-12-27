using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → SVGZ.</summary>
public sealed class WmfToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to SVGZ";
}
