using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for HEIC → PDF.</summary>
public sealed class HeicToPdfLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "HEIC to PDF";
}
