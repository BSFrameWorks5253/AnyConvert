using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → KEPUB.</summary>
public sealed class PmlToKepubLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to KEPUB";
}
