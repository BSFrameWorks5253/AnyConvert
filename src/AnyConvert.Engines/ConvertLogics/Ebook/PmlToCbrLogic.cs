using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → CBR.</summary>
public sealed class PmlToCbrLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to CBR";
}
