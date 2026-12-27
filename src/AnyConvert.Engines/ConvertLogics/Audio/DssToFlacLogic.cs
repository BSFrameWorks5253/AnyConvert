using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → FLAC.</summary>
public sealed class DssToFlacLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to FLAC";
}
