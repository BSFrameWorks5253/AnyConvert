using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → iCalendar.</summary>
public sealed class TomlToIcsLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to iCalendar";
}
