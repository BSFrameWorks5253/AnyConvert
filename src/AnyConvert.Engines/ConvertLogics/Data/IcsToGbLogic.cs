using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → GenBank.</summary>
public sealed class IcsToGbLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to GenBank";
}
