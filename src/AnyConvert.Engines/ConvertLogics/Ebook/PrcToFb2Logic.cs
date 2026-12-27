using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → FB2.</summary>
public sealed class PrcToFb2Logic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to FB2";
}
