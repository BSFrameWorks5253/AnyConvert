using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → PML.</summary>
public sealed class CbrToPmlLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to PML";
}
