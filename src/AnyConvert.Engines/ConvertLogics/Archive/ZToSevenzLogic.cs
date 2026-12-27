using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → 7Z.</summary>
public sealed class ZToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to 7Z";
}
