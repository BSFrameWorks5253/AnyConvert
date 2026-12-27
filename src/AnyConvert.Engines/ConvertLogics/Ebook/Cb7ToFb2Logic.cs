using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CB7 → FB2.</summary>
public sealed class Cb7ToFb2Logic : ConversionPairLogicBase
{
    public override string From => "cb7";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CB7 to FB2";
}
