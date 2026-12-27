using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → M4R.</summary>
public sealed class CavsToM4rLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to M4R";
}
