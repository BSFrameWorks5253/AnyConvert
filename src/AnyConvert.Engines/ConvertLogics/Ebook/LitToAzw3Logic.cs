using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → AZW3.</summary>
public sealed class LitToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to AZW3";
}
