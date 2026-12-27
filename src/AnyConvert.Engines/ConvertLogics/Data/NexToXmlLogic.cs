using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → XML.</summary>
public sealed class NexToXmlLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to XML";
}
