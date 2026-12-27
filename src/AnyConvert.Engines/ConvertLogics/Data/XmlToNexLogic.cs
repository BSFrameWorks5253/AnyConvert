using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → NEXUS.</summary>
public sealed class XmlToNexLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to NEXUS";
}
