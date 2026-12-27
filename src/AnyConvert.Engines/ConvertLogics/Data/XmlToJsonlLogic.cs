using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → JSON Lines.</summary>
public sealed class XmlToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to JSON Lines";
}
