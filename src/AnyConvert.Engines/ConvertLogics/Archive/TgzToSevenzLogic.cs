using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → 7Z.</summary>
public sealed class TgzToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to 7Z";
}
