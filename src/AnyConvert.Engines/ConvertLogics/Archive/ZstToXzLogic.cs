using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → XZ.</summary>
public sealed class ZstToXzLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to XZ";
}
