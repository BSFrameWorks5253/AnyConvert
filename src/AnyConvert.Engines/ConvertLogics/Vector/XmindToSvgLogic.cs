using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → SVG.</summary>
public sealed class XmindToSvgLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to SVG";
}
