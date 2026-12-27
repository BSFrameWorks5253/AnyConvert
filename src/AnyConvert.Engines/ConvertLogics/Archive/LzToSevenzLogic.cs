using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → 7Z.</summary>
public sealed class LzToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to 7Z";
}
