using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → TCR.</summary>
public sealed class ChmToTcrLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to TCR";
}
