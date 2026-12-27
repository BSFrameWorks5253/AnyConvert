using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → 7Z.</summary>
public sealed class XzToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to 7Z";
}
