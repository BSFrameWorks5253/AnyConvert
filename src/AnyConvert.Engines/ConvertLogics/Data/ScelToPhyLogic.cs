using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → PHYLIP.</summary>
public sealed class ScelToPhyLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to PHYLIP";
}
