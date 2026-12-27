using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → FB2.</summary>
public sealed class MobiToFb2Logic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to FB2";
}
