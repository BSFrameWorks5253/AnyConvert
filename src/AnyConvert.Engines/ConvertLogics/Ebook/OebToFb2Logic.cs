using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → FB2.</summary>
public sealed class OebToFb2Logic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to FB2";
}
