using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → Garry's Mod addon (GMA).</summary>
public sealed class ZipToGmaLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to Garry's Mod addon (GMA)";
}
