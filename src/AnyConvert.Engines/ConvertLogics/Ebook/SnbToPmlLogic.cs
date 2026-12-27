using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → PML.</summary>
public sealed class SnbToPmlLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to PML";
}
