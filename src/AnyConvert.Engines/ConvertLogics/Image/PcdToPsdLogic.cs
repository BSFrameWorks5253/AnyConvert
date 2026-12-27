using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → PSD.</summary>
public sealed class PcdToPsdLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to PSD";
}
