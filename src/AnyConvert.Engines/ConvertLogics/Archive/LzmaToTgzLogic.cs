using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → TAR.GZ.</summary>
public sealed class LzmaToTgzLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to TAR.GZ";
}
