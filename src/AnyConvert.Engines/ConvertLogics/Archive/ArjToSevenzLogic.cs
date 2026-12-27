using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → 7Z.</summary>
public sealed class ArjToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to 7Z";
}
