using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → MOBI.</summary>
public sealed class ChmToMobiLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to MOBI";
}
