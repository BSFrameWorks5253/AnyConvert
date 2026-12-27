using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → TCR.</summary>
public sealed class SnbToTcrLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to TCR";
}
