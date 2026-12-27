using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → AZW3.</summary>
public sealed class OebToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to AZW3";
}
