using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → SVG.</summary>
public sealed class WmfToSvgLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to SVG";
}
