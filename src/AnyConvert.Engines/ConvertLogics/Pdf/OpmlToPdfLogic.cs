using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OPML → PDF.</summary>
public sealed class OpmlToPdfLogic : ConversionPairLogicBase
{
    public override string From => "opml";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OPML to PDF";
}
