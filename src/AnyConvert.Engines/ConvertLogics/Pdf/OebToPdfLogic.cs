using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OEB → PDF.</summary>
public sealed class OebToPdfLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OEB to PDF";
}
