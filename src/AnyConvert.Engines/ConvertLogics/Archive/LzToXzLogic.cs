using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → XZ.</summary>
public sealed class LzToXzLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to XZ";
}
