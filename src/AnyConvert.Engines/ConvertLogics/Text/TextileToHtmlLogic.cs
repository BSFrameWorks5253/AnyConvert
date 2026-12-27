using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → HTML.</summary>
public sealed class TextileToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to HTML";
}
