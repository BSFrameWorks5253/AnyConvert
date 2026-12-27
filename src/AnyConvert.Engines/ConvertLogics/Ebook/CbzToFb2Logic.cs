using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → FB2.</summary>
public sealed class CbzToFb2Logic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to FB2";
}
