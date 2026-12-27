using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → GZ.</summary>
public sealed class XzToGzLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to GZ";
}
