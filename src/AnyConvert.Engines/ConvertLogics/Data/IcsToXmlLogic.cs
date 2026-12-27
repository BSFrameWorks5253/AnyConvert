using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → XML.</summary>
public sealed class IcsToXmlLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to XML";
}
