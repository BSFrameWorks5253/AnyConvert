using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MXL (compressed MusicXML) → AMR.</summary>
public sealed class MxlToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mxl";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MXL (compressed MusicXML) to AMR";
}
