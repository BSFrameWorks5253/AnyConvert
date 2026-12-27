using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSX → PPT.</summary>
public sealed class PpsxToPptLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSX to PPT";
}
