using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → MNG.</summary>
public sealed class PcdToMngLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to MNG";
}
