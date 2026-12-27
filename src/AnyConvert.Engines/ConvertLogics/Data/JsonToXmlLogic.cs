using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → XML.</summary>
public sealed class JsonToXmlLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to XML";
}
