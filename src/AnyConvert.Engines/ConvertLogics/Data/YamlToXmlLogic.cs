using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → XML.</summary>
public sealed class YamlToXmlLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to XML";
}
