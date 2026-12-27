using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → XML.</summary>
public sealed class GbToXmlLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to XML";
}
