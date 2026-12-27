using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → CBR.</summary>
public sealed class SnbToCbrLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to CBR";
}
