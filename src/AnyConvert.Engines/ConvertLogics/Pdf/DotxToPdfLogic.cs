using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DOTX → PDF.</summary>
public sealed class DotxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DOTX to PDF";
}
