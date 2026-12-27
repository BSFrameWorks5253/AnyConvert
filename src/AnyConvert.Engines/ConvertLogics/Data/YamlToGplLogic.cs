using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → GPL (GIMP palette).</summary>
public sealed class YamlToGplLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to GPL (GIMP palette)";
}
