using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → XZ.</summary>
public sealed class GzToXzLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to XZ";
}
