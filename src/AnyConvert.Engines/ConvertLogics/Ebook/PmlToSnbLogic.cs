using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → SNB.</summary>
public sealed class PmlToSnbLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to SNB";
}
