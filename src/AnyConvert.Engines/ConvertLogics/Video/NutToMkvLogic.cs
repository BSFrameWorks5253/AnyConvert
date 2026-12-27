using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MKV.</summary>
public sealed class NutToMkvLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MKV";
}
