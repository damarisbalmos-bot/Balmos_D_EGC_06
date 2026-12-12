// Varianta A: scenă de noapte
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class NightScene : Scene
{
    private Material _material = null!;
    private static readonly Vector3 MoonDirection = Vector3.Normalize(new Vector3(-0.45f, -0.8f, -0.35f));
    private const int LampCount = 4;
    private static readonly Vector3 LampColor = new(1.0f, 0.74f, 0.4f);
    private readonly Vector3[] _lampPositions = new Vector3[LampCount];
    private readonly Tween[] _lampPower = new Tween[LampCount];
    private readonly float[] _lampDelay = new float[LampCount];
    private bool _lampsOn;
    private const string ToggleLamps = "felinarele: aprinde / stinge pe rând";
    private Tween _spotPower = null!;
    public override IEnumerable<string> ActionNames => new[] { ToggleLamps };
    public override string Name => "noapte";

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 6.5f, 14.0f);
        CameraTarget = new Vector3(0.0f, 1.2f, 0.0f);

        _material = AddMaterial("noapte", "phong.vert", "night.frag")
            .Param("uKs", 0.0f, 1.5f, 0.35f)
            .Param("uShininess", 1.0f, 128.0f, 24.0f)
            .Param("uMoonStrength", 0.0f, 1.5f, 0.35f)
            .Param("uSpotAngle", 5.0f, 60.0f, 24.0f);
        _spotPower = Tween.Float(0, 0, 1, Easing.EaseInOut);
            
        Mesh ground = AddMesh(Shapes.Quad(30.0f, 24.0f));
        Mesh box = AddMesh(Shapes.Cube());

        SceneObject floor = AddObject("pavaj", ground, _material);
        floor.Transform.Rotation = new Vector3(-90, 0, 0);
        floor.Tint = new Color4(0.42f, 0.43f, 0.47f, 1.0f);

        SceneObject house = AddObject("casa 1", box, _material);
        house.Transform.Position = new Vector3(-7.0f, 1.6f, -8.5f);
        house.Transform.Scale = new Vector3(4.4f, 3.2f, 3.2f);   // scalare neuniformă (cerută de temă)
        house.Tint = new Color4(0.75f, 0.5f, 0.4f, 1.0f);
        Mesh cylinder = AddMesh(Shapes.Cylinder(0.5f, 1.0f, 32));
        Mesh bulb = AddMesh(Shapes.Sphere(0.14f, 16, 8));

        Vector3[] bases = { new(-5.5f, 0, -3.5f), new(5.5f, 0, -3.5f), new(-5.5f, 0, 4.5f), new(5.5f, 0, 4.5f) };
        for (int i = 0; i < LampCount; i++)
        {
            SceneObject pole = AddObject($"stâlp {i + 1}", cylinder, _material);
            pole.Transform.Position = bases[i] + new Vector3(0, 1.6f, 0);
            pole.Transform.Scale = new Vector3(0.18f, 3.2f, 0.18f);
            pole.Tint = new Color4(0.18f, 0.19f, 0.22f, 1.0f);

            _lampPositions[i] = bases[i] + new Vector3(0, 3.35f, 0);
            _lampPower[i] = Tween.Float(0.0f, 0.0f, 1.0f, Easing.EaseInOut);
            SceneObject b = AddObject($"bec {i + 1}", bulb);       // fără material: fără lumină
            b.Transform.Position = _lampPositions[i];
            b.Tint = new Color4(1.0f, 0.85f, 0.5f, 1.0f);
            b.ShowNormals = false;
        }
        input.Bind(ToggleLamps, Keys.D1);
    }
    public override void SetFrameUniforms(UniformSet frame)
    {
        base.SetFrameUniforms(frame);
        frame.Set("uAmbient", new Vector3(0.05f, 0.06f, 0.11f));
        frame.Set("uMoonDir", MoonDirection);
        frame.Set("uMoonColor", new Vector3(0.55f, 0.65f, 1.0f));
        Vector3 pos = Camera.Position;
        frame.Set("uSpotPos", pos);
        frame.Set("uSpotDir", Vector3.Normalize(Camera.Target - pos));
        frame.Set("uSpotPower", _spotPower.Scalar);
        for (int i = 0; i < LampCount; i++)
        {
            frame.Set($"uLampPos[{i}]", _lampPositions[i]);
            frame.Set($"uLampPower[{i}]", _lampPower[i].Scalar);
        }
        frame.Set("uLampColor", LampColor);
    }
    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        if (input.WasPressed(ToggleLamps))
        {
            _lampsOn = !_lampsOn;
            for (int i = 0; i < LampCount; i++)
                _lampDelay[i] = (_lampsOn ? i : LampCount - 1 - i) * 0.45f;   // pe rând
        }

        for (int i = 0; i < LampCount; i++)
        {
            if (_lampDelay[i] > 0.0f)
            {
                _lampDelay[i] -= dt;
                if (_lampDelay[i] <= 0.0f)
                    _lampPower[i].GoTo(_lampsOn ? 3.0f : 0.0f, 1.2f);   // tranziția lină
            }
            _lampPower[i].Update(dt);
        }
    }
}