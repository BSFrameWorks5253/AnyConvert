using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → AAC.</summary>
public sealed class ModToAacLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to AAC";
}
