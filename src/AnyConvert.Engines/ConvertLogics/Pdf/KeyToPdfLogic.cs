using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Keynote → PDF.</summary>
public sealed class KeyToPdfLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Keynote to PDF";
}
