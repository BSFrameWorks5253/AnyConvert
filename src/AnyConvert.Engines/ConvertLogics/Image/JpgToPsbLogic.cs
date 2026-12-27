using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → PSB.</summary>
public sealed class JpgToPsbLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to PSB";
}
