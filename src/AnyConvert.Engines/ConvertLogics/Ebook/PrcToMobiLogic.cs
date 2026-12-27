using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → MOBI.</summary>
public sealed class PrcToMobiLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to MOBI";
}
