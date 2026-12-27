using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → MOBI.</summary>
public sealed class TcrToMobiLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to MOBI";
}
