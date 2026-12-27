using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → Valve Texture (VTF).</summary>
public sealed class IlbmToVtfLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to Valve Texture (VTF)";
}
