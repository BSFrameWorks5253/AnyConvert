using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Org → PDF.</summary>
public sealed class OrgToPdfLogic : ConversionPairLogicBase
{
    public override string From => "org";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Org to PDF";
}
