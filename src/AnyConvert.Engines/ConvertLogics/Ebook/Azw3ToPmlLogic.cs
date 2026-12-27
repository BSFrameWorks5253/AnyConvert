using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW3 → PML.</summary>
public sealed class Azw3ToPmlLogic : ConversionPairLogicBase
{
    public override string From => "azw3";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW3 to PML";
}
