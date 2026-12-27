using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → XZ.</summary>
public sealed class IsoToXzLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to XZ";
}
