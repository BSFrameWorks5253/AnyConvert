using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → PS.</summary>
public sealed class XmindToPsLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to PS";
}
