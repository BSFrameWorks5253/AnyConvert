using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → PML.</summary>
public sealed class MobiToPmlLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to PML";
}
