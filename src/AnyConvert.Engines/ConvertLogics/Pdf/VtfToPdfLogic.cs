using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Valve Texture (VTF) → PDF.</summary>
public sealed class VtfToPdfLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Valve Texture (VTF) to PDF";
}
