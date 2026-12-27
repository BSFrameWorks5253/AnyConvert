using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → YAML.</summary>
public sealed class IcsToYamlLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to YAML";
}
