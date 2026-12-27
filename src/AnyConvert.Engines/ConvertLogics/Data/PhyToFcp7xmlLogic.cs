using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class PhyToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to Final Cut Pro 7 XML (Premiere)";
}
