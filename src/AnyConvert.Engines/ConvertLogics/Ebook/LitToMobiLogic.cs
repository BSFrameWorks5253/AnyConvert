using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → MOBI.</summary>
public sealed class LitToMobiLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to MOBI";
}
