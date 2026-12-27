using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → TAR.GZ.</summary>
public sealed class RarToTgzLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to TAR.GZ";
}
