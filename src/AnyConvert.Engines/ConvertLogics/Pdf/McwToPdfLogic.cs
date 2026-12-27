using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for MacWrite → PDF.</summary>
public sealed class McwToPdfLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "MacWrite to PDF";
}
