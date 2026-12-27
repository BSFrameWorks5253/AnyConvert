using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → TGA.</summary>
public sealed class CurToTgaLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to TGA";
}
