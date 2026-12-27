using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → MNG.</summary>
public sealed class JpgToMngLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to MNG";
}
