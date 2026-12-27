using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → OGV.</summary>
public sealed class MkvToOgvLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to OGV";
}
