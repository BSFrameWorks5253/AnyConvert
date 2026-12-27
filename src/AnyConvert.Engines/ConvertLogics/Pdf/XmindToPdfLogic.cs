using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XMind → PDF.</summary>
public sealed class XmindToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XMind to PDF";
}
