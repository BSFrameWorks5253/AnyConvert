using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → CBZ.</summary>
public sealed class OebToCbzLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to CBZ";
}
