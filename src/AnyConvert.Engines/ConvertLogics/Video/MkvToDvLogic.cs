using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → DV.</summary>
public sealed class MkvToDvLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to DV";
}
