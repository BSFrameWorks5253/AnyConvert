using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → FB2.</summary>
public sealed class TcrToFb2Logic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to FB2";
}
