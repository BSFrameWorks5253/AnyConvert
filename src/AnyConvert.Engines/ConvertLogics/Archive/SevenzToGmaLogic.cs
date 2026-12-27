using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → Garry's Mod addon (GMA).</summary>
public sealed class SevenzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to Garry's Mod addon (GMA)";
}
