using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MXL (compressed MusicXML) → WEBA.</summary>
public sealed class MxlToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mxl";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MXL (compressed MusicXML) to WEBA";
}
