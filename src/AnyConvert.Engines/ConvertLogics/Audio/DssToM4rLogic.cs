using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → M4R.</summary>
public sealed class DssToM4rLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to M4R";
}
