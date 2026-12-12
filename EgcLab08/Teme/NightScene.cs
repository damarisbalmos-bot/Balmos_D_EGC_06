// Varianta A: scenă de noapte
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class NightScene : Scene
{
    private Material _material = null!;
    private static readonly Vector3 MoonDirection = Vector3.Normalize(new Vector3(-0.45f, -0.8f, -0.35f));

    public override string Name => "noapte";

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 6.5f, 14.0f);
        CameraTarget = new Vector3(0.0f, 1.2f, 0.0f);

        _material = AddMaterial("noapte", "phong.vert", "night.frag")
            .Param("uKs", 0.0f, 1.5f, 0.35f)
            .Param("uShininess", 1.0f, 128.0f, 24.0f)
            .Param("uMoonStrength", 0.0f, 1.5f, 0.35f);
        Mesh ground = AddMesh(Shapes.Quad(30.0f, 24.0f));
        Mesh box = AddMesh(Shapes.Cube());

        SceneObject floor = AddObject("pavaj", ground, _material);
        floor.Transform.Rotation = new Vector3(-90, 0, 0);
        floor.Tint = new Color4(0.42f, 0.43f, 0.47f, 1.0f);

        SceneObject house = AddObject("casa 1", box, _material);
        house.Transform.Position = new Vector3(-7.0f, 1.6f, -8.5f);
        house.Transform.Scale = new Vector3(4.4f, 3.2f, 3.2f);   // scalare neuniformă (cerută de temă)
        house.Tint = new Color4(0.75f, 0.5f, 0.4f, 1.0f);
    }
    public override void SetFrameUniforms(UniformSet frame)
    {
        base.SetFrameUniforms(frame);
        frame.Set("uAmbient", new Vector3(0.05f, 0.06f, 0.11f));
        frame.Set("uMoonDir", MoonDirection);
        frame.Set("uMoonColor", new Vector3(0.55f, 0.65f, 1.0f));
    }
}