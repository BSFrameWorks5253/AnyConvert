using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MusicXML → WMA.</summary>
public sealed class MusicxmlToWmaLogic : ConversionPairLogicBase
{
    public override string From => "musicxml";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MusicXML to WMA";
}
