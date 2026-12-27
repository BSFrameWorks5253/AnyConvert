using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Garry's Mod addon (GMA) → GZ.</summary>
public sealed class GmaToGzLogic : ConversionPairLogicBase
{
    public override string From => "gma";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Garry's Mod addon (GMA) to GZ";
}
