using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → MOBI.</summary>
public sealed class CbcToMobiLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to MOBI";
}
