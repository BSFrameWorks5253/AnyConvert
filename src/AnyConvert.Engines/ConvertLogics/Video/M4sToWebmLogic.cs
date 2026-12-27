using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → WEBM.</summary>
public sealed class M4sToWebmLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to WEBM";
}
