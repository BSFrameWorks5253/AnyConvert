using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → NUT.</summary>
public sealed class IvfToNutLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to NUT";
}
