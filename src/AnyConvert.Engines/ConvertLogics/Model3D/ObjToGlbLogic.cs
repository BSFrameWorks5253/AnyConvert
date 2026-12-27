using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for OBJ → GLB.</summary>
public sealed class ObjToGlbLogic : ConversionPairLogicBase
{
    public override string From => "obj";
    public override string To => "glb";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "OBJ to GLB";
}
