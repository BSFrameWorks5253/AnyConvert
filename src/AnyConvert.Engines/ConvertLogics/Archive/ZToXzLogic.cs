using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → XZ.</summary>
public sealed class ZToXzLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to XZ";
}
