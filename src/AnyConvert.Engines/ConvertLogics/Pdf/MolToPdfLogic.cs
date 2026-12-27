using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for MOL → PDF.</summary>
public sealed class MolToPdfLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "MOL to PDF";
}
