using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → YUV4MPEG2.</summary>
public sealed class ModToY4mLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "y4m";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to YUV4MPEG2";
}
