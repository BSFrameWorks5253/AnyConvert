using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → PML.</summary>
public sealed class OebToPmlLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to PML";
}
