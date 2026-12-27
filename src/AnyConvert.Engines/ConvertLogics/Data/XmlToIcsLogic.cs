using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → iCalendar.</summary>
public sealed class XmlToIcsLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to iCalendar";
}
