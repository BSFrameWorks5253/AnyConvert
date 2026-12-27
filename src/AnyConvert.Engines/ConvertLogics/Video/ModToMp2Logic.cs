using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MP2.</summary>
public sealed class ModToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MP2";
}
