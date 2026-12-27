using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → Garry's Mod addon (GMA).</summary>
public sealed class TgzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to Garry's Mod addon (GMA)";
}
