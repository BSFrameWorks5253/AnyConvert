using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → AMR.</summary>
public sealed class WebmToAmrLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to AMR";
}
