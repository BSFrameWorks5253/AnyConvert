using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro 7 XML (Premiere) → YAML.</summary>
public sealed class Fcp7xmlToYamlLogic : ConversionPairLogicBase
{
    public override string From => "fcp7xml";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro 7 XML (Premiere) to YAML";
}
