using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → GZ.</summary>
public sealed class TlzToGzLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to GZ";
}
