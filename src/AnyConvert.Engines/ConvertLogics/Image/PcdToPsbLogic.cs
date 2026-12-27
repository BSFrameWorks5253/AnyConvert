using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → PSB.</summary>
public sealed class PcdToPsbLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to PSB";
}
