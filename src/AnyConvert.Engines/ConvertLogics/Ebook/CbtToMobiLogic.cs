using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → MOBI.</summary>
public sealed class CbtToMobiLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to MOBI";
}
