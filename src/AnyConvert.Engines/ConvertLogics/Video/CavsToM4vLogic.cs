using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → M4V.</summary>
public sealed class CavsToM4vLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to M4V";
}
