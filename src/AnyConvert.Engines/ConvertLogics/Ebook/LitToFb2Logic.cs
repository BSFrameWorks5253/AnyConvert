using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → FB2.</summary>
public sealed class LitToFb2Logic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to FB2";
}
