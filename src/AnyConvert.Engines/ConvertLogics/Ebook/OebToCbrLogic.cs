using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → CBR.</summary>
public sealed class OebToCbrLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to CBR";
}
