using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → RB.</summary>
public sealed class PmlToRbLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to RB";
}
