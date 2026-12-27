using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → TAR.GZ.</summary>
public sealed class IsoToTgzLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to TAR.GZ";
}
