using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → ACT (Adobe Color Table).</summary>
public sealed class IcsToActLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to ACT (Adobe Color Table)";
}
