using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → 7Z.</summary>
public sealed class LhaToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to 7Z";
}
