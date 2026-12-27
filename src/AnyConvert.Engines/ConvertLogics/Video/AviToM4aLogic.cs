using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → M4A.</summary>
public sealed class AviToM4aLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to M4A";
}
