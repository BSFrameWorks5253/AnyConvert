using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → MOBI.</summary>
public sealed class PmlToMobiLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to MOBI";
}
