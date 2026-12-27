using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → AMR.</summary>
public sealed class DssToAmrLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to AMR";
}
