using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → TTA.</summary>
public sealed class DssToTtaLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to TTA";
}
