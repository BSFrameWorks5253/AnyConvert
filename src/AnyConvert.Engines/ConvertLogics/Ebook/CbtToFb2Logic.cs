using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → FB2.</summary>
public sealed class CbtToFb2Logic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to FB2";
}
