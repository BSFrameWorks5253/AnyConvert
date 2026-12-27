using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → 7Z.</summary>
public sealed class TlzToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to 7Z";
}
