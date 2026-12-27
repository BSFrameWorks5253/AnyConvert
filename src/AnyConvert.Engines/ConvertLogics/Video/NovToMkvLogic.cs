using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → MKV.</summary>
public sealed class NovToMkvLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to MKV";
}
