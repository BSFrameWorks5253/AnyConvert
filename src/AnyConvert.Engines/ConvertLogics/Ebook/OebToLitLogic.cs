using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → LIT.</summary>
public sealed class OebToLitLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to LIT";
}
