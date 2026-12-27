using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → PML.</summary>
public sealed class AzwToPmlLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to PML";
}
