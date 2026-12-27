using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → PHYLIP.</summary>
public sealed class FcpxmlToPhyLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to PHYLIP";
}
