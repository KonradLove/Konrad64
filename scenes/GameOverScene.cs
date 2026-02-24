using CSProject.gui;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;
using static OpenTK.Graphics.OpenGL.GL;
using CSProject.entities;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Windowing.Common;

namespace CSProject.scenes
{
    internal class GameOverScene : Scene
    {
        Skybox skybox;
        private MouseState mouse;
        private Button button;
        public GameOverScene(MouseState mouse, EntityManager entityManager, GUIManager guiManager, SceneManager sceneManager) : base(entityManager, guiManager, sceneManager)
        {
            this.mouse = mouse;
        }
        Entity player;
        public override void Start()
        {
            MainWindow.instance.CursorState = CursorState.Normal;
            Toolbox.camera.position = new Vector3(0f, 0f, 0f);
            player = entityManager.addEntity(new Entity(new Vector3(0, 0, -2), Toolbox.models["playerhead"]));

            guiManager.Add(new GUIText(new Vector2(-2.4f, 3f), 0.5f, Fonts.FONT_LARGE, "*GAME OVER*"));

            skybox = new Skybox("BlueSky", Toolbox.camera, OBJLoader.loadOBJ("Cube"), OpenTK.Mathematics.Color4.Red);
            button = (Button)guiManager.Add(new Button(new Vector2(-3f,-3f), new Vector2(1.5f,0.8f), "Menu", mouse, OpenTK.Mathematics.Color4.Red, delegate ()
            {
                sceneManager.SwitchScene(new IntroScene(mouse, entityManager, guiManager, sceneManager));
            }, Fonts.FONT_SMALL));

        }
        public override void Update()
        {
            base.Update();
            Vector2 mousePos = mouse.Position*new Vector2(2f/1920f, 2f/1080f);
            mousePos -= Vector2.One;
            Vector3 screenPos = new Vector3(mousePos.X, mousePos.Y, 0f);
            Vector3 dir = (player.position - screenPos);
            dir.Normalize();

            float yaw = (float)Math.Atan2(dir.X, dir.Z);
            float pitch = (float)Math.Asin(dir.Y);

            player.rotation.X = -pitch+MathF.PI;
            player.rotation.Y = -yaw;
            player.rotation.Z = MathF.PI;

            Toolbox.camera.rotation = new Vector3(mousePos.Y/10f, mousePos.X/10f, 0f);

            //Toolbox.camera.rotation.Y += Time.deltaTime;

        }
        public override void Render()
        {
            Clear(ClearBufferMask.DepthBufferBit);


            Disable(EnableCap.CullFace);
            skybox.Render();
            Enable(EnableCap.CullFace);
            base.Render();

        }
        public override void OnClose()
        {

        }
    }
}
