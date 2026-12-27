using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → MOBI.</summary>
public sealed class OebToMobiLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to MOBI";
}
