using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → FB2.</summary>
public sealed class RbToFb2Logic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to FB2";
}
