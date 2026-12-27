using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → MKA.</summary>
public sealed class CavsToMkaLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to MKA";
}
