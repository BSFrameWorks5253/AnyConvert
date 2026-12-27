using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → FB2.</summary>
public sealed class CbrToFb2Logic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to FB2";
}
