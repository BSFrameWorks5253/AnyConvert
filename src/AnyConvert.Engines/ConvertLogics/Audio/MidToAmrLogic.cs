using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → AMR.</summary>
public sealed class MidToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to AMR";
}
