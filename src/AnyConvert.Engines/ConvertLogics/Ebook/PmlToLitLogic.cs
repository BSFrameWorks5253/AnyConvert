using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → LIT.</summary>
public sealed class PmlToLitLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to LIT";
}
