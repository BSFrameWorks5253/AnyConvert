using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → MNG.</summary>
public sealed class HeicToMngLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to MNG";
}
