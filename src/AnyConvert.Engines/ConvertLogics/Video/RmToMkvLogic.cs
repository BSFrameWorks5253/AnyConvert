using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MKV.</summary>
public sealed class RmToMkvLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MKV";
}
