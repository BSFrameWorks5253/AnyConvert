using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → AsciiDoc.</summary>
public sealed class DbkToAdocLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "adoc";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to AsciiDoc";
}
