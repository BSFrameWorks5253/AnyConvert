using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → HTML.</summary>
public sealed class ManToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to HTML";
}
