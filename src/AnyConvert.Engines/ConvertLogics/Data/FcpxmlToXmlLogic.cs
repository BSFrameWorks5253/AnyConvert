using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → XML.</summary>
public sealed class FcpxmlToXmlLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to XML";
}
