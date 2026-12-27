using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → CBR.</summary>
public sealed class MobiToCbrLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to CBR";
}
