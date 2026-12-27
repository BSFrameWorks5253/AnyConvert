using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → RB.</summary>
public sealed class LitToRbLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to RB";
}
