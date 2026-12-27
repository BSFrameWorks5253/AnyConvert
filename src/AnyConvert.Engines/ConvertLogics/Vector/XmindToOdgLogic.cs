using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → ODG.</summary>
public sealed class XmindToOdgLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to ODG";
}
