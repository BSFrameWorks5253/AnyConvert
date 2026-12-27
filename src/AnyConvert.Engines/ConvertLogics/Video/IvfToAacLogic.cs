using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → AAC.</summary>
public sealed class IvfToAacLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to AAC";
}
