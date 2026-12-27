using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → LIT.</summary>
public sealed class RbToLitLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to LIT";
}
