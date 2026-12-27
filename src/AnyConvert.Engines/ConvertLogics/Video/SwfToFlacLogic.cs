using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → FLAC.</summary>
public sealed class SwfToFlacLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to FLAC";
}
