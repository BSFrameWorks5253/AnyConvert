using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → WEBM.</summary>
public sealed class IvfToWebmLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to WEBM";
}
