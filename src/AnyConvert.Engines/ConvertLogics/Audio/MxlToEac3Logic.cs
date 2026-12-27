using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MXL (compressed MusicXML) → E-AC3.</summary>
public sealed class MxlToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mxl";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MXL (compressed MusicXML) to E-AC3";
}
