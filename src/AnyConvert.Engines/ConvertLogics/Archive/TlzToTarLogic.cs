using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → TAR.</summary>
public sealed class TlzToTarLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to TAR";
}
