using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → FLAC.</summary>
public sealed class QtaToFlacLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to FLAC";
}
