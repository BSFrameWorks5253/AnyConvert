using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → PPT.</summary>
public sealed class KeyToPptLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to PPT";
}
