using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → WMA.</summary>
public sealed class DssToWmaLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to WMA";
}
