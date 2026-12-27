using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → XZ.</summary>
public sealed class LhaToXzLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to XZ";
}
