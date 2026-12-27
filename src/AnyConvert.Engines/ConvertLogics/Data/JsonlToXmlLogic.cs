using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → XML.</summary>
public sealed class JsonlToXmlLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to XML";
}
