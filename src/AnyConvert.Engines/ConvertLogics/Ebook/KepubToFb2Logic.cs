using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → FB2.</summary>
public sealed class KepubToFb2Logic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to FB2";
}
