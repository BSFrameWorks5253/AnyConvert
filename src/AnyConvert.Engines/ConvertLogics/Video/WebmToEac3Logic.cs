using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → E-AC3.</summary>
public sealed class WebmToEac3Logic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to E-AC3";
}
