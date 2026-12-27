using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MPEG.</summary>
public sealed class ModToMpgLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MPEG";
}
