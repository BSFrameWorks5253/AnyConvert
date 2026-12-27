using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → 7Z.</summary>
public sealed class IsoToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to 7Z";
}
