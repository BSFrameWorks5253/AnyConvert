using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → FLAC.</summary>
public sealed class DsfToFlacLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to FLAC";
}
