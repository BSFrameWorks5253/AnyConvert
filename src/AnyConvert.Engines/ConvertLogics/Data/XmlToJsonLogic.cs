using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → JSON.</summary>
public sealed class XmlToJsonLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to JSON";
}
