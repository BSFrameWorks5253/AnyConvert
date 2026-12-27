using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MXL (compressed MusicXML) → OPUS.</summary>
public sealed class MxlToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mxl";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MXL (compressed MusicXML) to OPUS";
}
