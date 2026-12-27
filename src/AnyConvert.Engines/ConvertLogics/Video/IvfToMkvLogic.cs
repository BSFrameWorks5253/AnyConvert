using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → MKV.</summary>
public sealed class IvfToMkvLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to MKV";
}
