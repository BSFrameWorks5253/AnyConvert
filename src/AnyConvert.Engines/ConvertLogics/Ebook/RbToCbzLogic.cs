using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → CBZ.</summary>
public sealed class RbToCbzLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to CBZ";
}
