using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → RB.</summary>
public sealed class OebToRbLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to RB";
}
