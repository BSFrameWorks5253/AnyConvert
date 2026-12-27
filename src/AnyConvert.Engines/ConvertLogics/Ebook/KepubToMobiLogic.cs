using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → MOBI.</summary>
public sealed class KepubToMobiLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to MOBI";
}
