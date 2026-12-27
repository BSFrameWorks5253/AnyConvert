using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → AMR.</summary>
public sealed class CavsToAmrLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to AMR";
}
