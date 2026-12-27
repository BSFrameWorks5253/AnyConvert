using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → iCalendar.</summary>
public sealed class YamlToIcsLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to iCalendar";
}
