using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Krita (KRA) → PDF.</summary>
public sealed class KraToPdfLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Krita (KRA) to PDF";
}
