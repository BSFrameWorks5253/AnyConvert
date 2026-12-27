using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → PHYLIP.</summary>
public sealed class XmlToPhyLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to PHYLIP";
}
