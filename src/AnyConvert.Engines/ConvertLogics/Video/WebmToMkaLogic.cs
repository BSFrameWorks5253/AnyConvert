using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MKA.</summary>
public sealed class WebmToMkaLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MKA";
}
