using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MXL (compressed MusicXML) → AIFF.</summary>
public sealed class MxlToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mxl";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MXL (compressed MusicXML) to AIFF";
}
