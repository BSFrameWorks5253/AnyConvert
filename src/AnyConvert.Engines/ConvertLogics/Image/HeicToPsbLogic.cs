using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → PSB.</summary>
public sealed class HeicToPsbLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to PSB";
}
