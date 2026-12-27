using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → AVI.</summary>
public sealed class CavsToAviLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to AVI";
}
