using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → Markdown.</summary>
public sealed class TextileToMdLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to Markdown";
}
