using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → 7Z.</summary>
public sealed class ZstToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to 7Z";
}
