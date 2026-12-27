using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → DDS.</summary>
public sealed class PdnToDdsLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to DDS";
}
