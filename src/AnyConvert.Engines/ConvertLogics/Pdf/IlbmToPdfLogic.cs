using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → PDF.</summary>
public sealed class IlbmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to PDF";
}
