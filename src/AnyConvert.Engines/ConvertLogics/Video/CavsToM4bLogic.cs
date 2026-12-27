using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → M4B.</summary>
public sealed class CavsToM4bLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to M4B";
}
