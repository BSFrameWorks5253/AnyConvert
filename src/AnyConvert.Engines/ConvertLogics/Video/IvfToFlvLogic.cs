using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → FLV.</summary>
public sealed class IvfToFlvLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to FLV";
}
