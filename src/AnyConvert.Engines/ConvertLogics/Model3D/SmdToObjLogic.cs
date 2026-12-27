using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Studiomdl data (SMD) → OBJ.</summary>
public sealed class SmdToObjLogic : ConversionPairLogicBase
{
    public override string From => "smd";
    public override string To => "obj";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Studiomdl data (SMD) to OBJ";
}
