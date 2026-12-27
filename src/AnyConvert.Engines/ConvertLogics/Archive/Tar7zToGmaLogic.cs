using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → Garry's Mod addon (GMA).</summary>
public sealed class Tar7zToGmaLogic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to Garry's Mod addon (GMA)";
}
