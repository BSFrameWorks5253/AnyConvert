using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → WEBM.</summary>
public sealed class MovToWebmLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to WEBM";
}
