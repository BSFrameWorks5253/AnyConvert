using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro 7 XML (Premiere) → XML.</summary>
public sealed class Fcp7xmlToXmlLogic : ConversionPairLogicBase
{
    public override string From => "fcp7xml";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro 7 XML (Premiere) to XML";
}
