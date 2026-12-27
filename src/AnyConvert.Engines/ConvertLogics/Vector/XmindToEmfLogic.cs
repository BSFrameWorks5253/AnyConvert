using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → EMF.</summary>
public sealed class XmindToEmfLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to EMF";
}
