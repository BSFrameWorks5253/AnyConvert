using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → PML.</summary>
public sealed class CbzToPmlLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to PML";
}
