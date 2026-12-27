using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → CBR.</summary>
public sealed class LitToCbrLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to CBR";
}
