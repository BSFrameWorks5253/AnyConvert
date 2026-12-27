using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → CBR.</summary>
public sealed class RbToCbrLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to CBR";
}
