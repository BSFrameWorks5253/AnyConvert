using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → PES.</summary>
public sealed class XmindToPesLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to PES";
}
