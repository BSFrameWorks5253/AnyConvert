using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MOV.</summary>
public sealed class WebmToMovLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MOV";
}
