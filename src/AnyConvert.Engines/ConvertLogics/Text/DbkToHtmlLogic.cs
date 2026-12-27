using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → HTML.</summary>
public sealed class DbkToHtmlLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "html";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to HTML";
}
