using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → XML.</summary>
public sealed class PhyToXmlLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to XML";
}
