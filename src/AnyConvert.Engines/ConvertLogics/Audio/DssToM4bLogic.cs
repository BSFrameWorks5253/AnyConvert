using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → M4B.</summary>
public sealed class DssToM4bLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to M4B";
}
