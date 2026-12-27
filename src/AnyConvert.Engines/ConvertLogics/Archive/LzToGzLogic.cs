using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → GZ.</summary>
public sealed class LzToGzLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to GZ";
}
