using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class NexToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to Final Cut Pro 7 XML (Premiere)";
}
