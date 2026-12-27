using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → GZ.</summary>
public sealed class IsoToGzLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to GZ";
}
