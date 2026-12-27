using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → YAML.</summary>
public sealed class XmlToYamlLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to YAML";
}
