using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Garry's Mod addon (GMA) → 7Z.</summary>
public sealed class GmaToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "gma";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Garry's Mod addon (GMA) to 7Z";
}
