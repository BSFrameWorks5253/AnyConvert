using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → PML.</summary>
public sealed class KepubToPmlLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to PML";
}
