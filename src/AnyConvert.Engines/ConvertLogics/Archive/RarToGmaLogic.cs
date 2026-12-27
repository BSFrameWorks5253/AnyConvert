using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → Garry's Mod addon (GMA).</summary>
public sealed class RarToGmaLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to Garry's Mod addon (GMA)";
}
