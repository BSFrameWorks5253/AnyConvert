using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → PML.</summary>
public sealed class ChmToPmlLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to PML";
}
