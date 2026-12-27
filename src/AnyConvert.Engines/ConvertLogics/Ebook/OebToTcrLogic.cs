using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → TCR.</summary>
public sealed class OebToTcrLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to TCR";
}
