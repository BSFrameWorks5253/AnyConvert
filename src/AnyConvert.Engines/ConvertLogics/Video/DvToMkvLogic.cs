using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MKV.</summary>
public sealed class DvToMkvLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MKV";
}
