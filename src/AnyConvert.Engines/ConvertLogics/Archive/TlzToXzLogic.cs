using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → XZ.</summary>
public sealed class TlzToXzLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to XZ";
}
