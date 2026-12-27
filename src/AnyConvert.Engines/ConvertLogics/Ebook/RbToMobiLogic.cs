using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → MOBI.</summary>
public sealed class RbToMobiLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to MOBI";
}
