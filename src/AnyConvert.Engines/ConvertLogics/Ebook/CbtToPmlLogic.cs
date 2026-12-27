using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → PML.</summary>
public sealed class CbtToPmlLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to PML";
}
