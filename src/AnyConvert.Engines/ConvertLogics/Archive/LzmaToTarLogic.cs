using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → TAR.</summary>
public sealed class LzmaToTarLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to TAR";
}
