using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Pocket Word → PDF.</summary>
public sealed class PswToPdfLogic : ConversionPairLogicBase
{
    public override string From => "psw";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Pocket Word to PDF";
}
