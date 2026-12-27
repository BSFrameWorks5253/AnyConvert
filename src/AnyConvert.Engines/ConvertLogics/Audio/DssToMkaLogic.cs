using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → MKA.</summary>
public sealed class DssToMkaLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to MKA";
}
