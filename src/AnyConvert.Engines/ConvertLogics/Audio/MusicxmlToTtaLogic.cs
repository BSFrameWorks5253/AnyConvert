using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → TTA.</summary>
public sealed class MusicxmlToTtaLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to TTA";
}
