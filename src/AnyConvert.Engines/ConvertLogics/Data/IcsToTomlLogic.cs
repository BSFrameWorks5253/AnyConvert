using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → TOML.</summary>
public sealed class IcsToTomlLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to TOML";
}
