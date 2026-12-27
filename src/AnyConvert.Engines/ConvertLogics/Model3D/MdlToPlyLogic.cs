using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Source model (MDL) → PLY.</summary>
public sealed class MdlToPlyLogic : ConversionPairLogicBase
{
    public override string From => "mdl";
    public override string To => "ply";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Source model (MDL) to PLY";
}
