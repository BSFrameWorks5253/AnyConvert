using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → HTML.</summary>
public sealed class MhtmlToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to HTML";
}
