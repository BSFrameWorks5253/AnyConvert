using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for EMF → PDF.</summary>
public sealed class EmfToPdfLogic : ConversionPairLogicBase
{
    public override string From => "emf";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "EMF to PDF";
}
