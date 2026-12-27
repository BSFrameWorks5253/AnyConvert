using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → PML.</summary>
public sealed class CbcToPmlLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to PML";
}
