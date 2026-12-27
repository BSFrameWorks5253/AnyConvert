using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MOV.</summary>
public sealed class CavsToMovLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MOV";
}
