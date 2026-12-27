using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → TAR.</summary>
public sealed class TgzToTarLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to TAR";
}
