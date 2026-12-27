using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → TAR.GZ.</summary>
public sealed class ZstToTgzLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to TAR.GZ";
}
