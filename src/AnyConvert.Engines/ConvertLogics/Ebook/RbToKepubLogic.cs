using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → KEPUB.</summary>
public sealed class RbToKepubLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to KEPUB";
}
