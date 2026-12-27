using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → PHYLIP.</summary>
public sealed class PlistToPhyLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to PHYLIP";
}
