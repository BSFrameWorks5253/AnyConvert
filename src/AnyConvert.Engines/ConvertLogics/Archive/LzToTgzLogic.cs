using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → TAR.GZ.</summary>
public sealed class LzToTgzLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to TAR.GZ";
}
