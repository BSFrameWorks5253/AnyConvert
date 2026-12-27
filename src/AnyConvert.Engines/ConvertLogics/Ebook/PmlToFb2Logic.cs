using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → FB2.</summary>
public sealed class PmlToFb2Logic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to FB2";
}
