using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → XZ.</summary>
public sealed class ArjToXzLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to XZ";
}
