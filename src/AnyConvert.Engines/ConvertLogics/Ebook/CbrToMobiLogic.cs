using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → MOBI.</summary>
public sealed class CbrToMobiLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to MOBI";
}
