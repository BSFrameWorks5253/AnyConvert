using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CB7 → PDF.</summary>
public sealed class Cb7ToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cb7";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CB7 to PDF";
}
