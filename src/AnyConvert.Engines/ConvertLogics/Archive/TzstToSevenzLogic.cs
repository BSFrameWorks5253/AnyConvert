using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → 7Z.</summary>
public sealed class TzstToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to 7Z";
}
