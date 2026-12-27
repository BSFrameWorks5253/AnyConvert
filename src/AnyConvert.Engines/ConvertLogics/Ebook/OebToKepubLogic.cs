using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → KEPUB.</summary>
public sealed class OebToKepubLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to KEPUB";
}
