using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for POTX → PDF.</summary>
public sealed class PotxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "POTX to PDF";
}
