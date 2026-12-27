using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → MOBI.</summary>
public sealed class CbzToMobiLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to MOBI";
}
