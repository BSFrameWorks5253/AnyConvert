using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MKV.</summary>
public sealed class ModToMkvLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MKV";
}
