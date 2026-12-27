using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → WEBA.</summary>
public sealed class DssToWebaLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to WEBA";
}
