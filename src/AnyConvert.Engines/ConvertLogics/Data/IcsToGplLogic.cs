using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → GPL (GIMP palette).</summary>
public sealed class IcsToGplLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to GPL (GIMP palette)";
}
