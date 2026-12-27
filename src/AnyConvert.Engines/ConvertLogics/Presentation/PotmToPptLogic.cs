using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTM → PPT.</summary>
public sealed class PotmToPptLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTM to PPT";
}
