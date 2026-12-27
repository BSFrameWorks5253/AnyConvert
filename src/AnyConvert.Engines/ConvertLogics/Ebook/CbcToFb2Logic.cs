using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → FB2.</summary>
public sealed class CbcToFb2Logic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to FB2";
}
