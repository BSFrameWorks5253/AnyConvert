using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for BAK → PDF.</summary>
public sealed class BakToPdfLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "BAK to PDF";
}
