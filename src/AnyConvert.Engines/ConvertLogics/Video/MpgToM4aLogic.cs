using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → M4A.</summary>
public sealed class MpgToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to M4A";
}
