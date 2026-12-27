using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → TAR.</summary>
public sealed class LzToTarLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to TAR";
}
