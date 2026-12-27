using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for LIT → PDF.</summary>
public sealed class LitToPdfLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "LIT to PDF";
}
