using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → FLAC.</summary>
public sealed class ModToFlacLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to FLAC";
}
