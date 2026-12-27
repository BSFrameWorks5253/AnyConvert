using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → TAR.GZ.</summary>
public sealed class TlzToTgzLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to TAR.GZ";
}
