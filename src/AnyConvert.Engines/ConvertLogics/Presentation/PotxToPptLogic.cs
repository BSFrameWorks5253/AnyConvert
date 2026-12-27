using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTX → PPT.</summary>
public sealed class PotxToPptLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTX to PPT";
}
