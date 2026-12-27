using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → YAML.</summary>
public sealed class FcpxmlToYamlLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to YAML";
}
