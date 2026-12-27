using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for FB2 → PDF.</summary>
public sealed class Fb2ToPdfLogic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "FB2 to PDF";
}
