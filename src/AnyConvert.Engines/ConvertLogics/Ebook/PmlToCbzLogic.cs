using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → CBZ.</summary>
public sealed class PmlToCbzLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to CBZ";
}
