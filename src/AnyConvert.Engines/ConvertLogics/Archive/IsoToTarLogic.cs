using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → TAR.</summary>
public sealed class IsoToTarLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to TAR";
}
