using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using static OpenTK.Graphics.OpenGL.GL;
using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.GraphicsLibraryFramework;
using CSProject.gui;
using CSProject.shaders;
using CSProject.scenes;

namespace CSProject
{
    internal class MainWindow : GameWindow
    {
        SceneManager sceneManager;
        EntityManager entities = new EntityManager();
        GUIManager gui;
        public static MainWindow instance;
        public MainWindow() : base(
            GameWindowSettings.Default,
            new NativeWindowSettings()
            {
                Title = "CS Project",                   //Title of the window
                ClientSize = new Vector2i(1920, 1080),    //Window size
                WindowBorder = WindowBorder.Fixed,      //Window cannot be resized
                StartVisible = false,                   //Window only set visible after initialised to avoid funny behaviour
                StartFocused = true,                    //Focuses the window upon creation
                Vsync = VSyncMode.On,                   //Frame rate matched to monitors frame rate
                API = ContextAPI.OpenGL,                //Using OpenGL
                Profile = ContextProfile.Core,          //Core OpenGL
                APIVersion = new Version(3, 3)          //OpenGL version 3.3
            })
        {
            CenterWindow();
            instance = this;
        }
        protected override void OnKeyDown(KeyboardKeyEventArgs e)
        {
            Keyboard.keyDown(e.Key);
            base.OnKeyDown(e);
            
        }
        protected override void OnKeyUp(KeyboardKeyEventArgs e)
        {
            Keyboard.keyUp(e.Key);
            base.OnKeyUp(e);
        }
        
        protected override void OnLoad()
        {
            IsVisible = true;
            CursorState = CursorState.Grabbed;
            ClearColor(OpenTK.Mathematics.Color4.DarkCyan); //i like this colour
            Enable(EnableCap.DepthTest);        //For later on when 3d stuff is happening
            Enable(EnableCap.CullFace);
            CullFace(CullFaceMode.Back);
            Toolbox.camera = new Camera(new Vector3(0f, 3f, 2f), Vector3.Zero);
            Toolbox.initToolbox();
            FrontFace(FrontFaceDirection.Ccw);
            DefaultShader shader = new DefaultShader(Toolbox.camera);
            Toolbox.shaders.Add("default", shader);
            Toolbox.shaders.Add("complex", new ComplexEntityShader(Toolbox.camera));
            Toolbox.shaders.Add("whiteboard", new WhiteboardShader(Toolbox.camera));
            Toolbox.shaders.Add("water", new WaterShader(Toolbox.camera));

            gui = new GUIManager(1080f / 1920f);
            sceneManager = new SceneManager(entities, gui);

            Toolbox.maps.Add("castle", MapManager.LoadMap("CastleGrounds", entities, sceneManager));
            Toolbox.maps.Add("bobomb", MapManager.LoadMap("CastleInterior", entities, sceneManager));
            Toolbox.maps.Add("castleinterior", MapManager.LoadMap("CastleInterior", entities, sceneManager));

            //Toolbox.maps.Add("castle", new Map("Castle", "Castle/", new string[] { "grass", "sand", "roof", "wall", "path", "bricks", "underwater" }, new string[] { "Tree", "Window", "Window2", "Flag" }, 50f, entities, new Vector3(-30, 0, 0)));
            //Toolbox.maps.Add("bobomb", new Map("Bobomb", "bobomb/", new string[] { "12436720_c", "6B2D96F_c", "359289F2_c", "10E99677_c", "3F485258_c", "C1DF883_c", "3D49A9D5_c", "6C631877_c", "1B46C8C_c", "1FAAE88D_c", "6B1A233B_c", "6E3A21B_c", "41A41EE3_c", "574B138E_c" }, new string[] { "4020CDFE_c", "275F399C_c" }, 25f, entities, new Vector3(-30, 50, 0)));
            //Toolbox.maps.Add("castleinterior", new Map("CastleInterior", "Castle/", new string[] { "Carpet", "Banister", "wall", "path" }, new string[] { "Window", "Window2" }, 50f, entities, new Vector3(0, 30, 0)));

            Fonts.initFonts();



            sceneManager.LoadScene(new IntroScene(MouseState, entities, gui, sceneManager));
            //sceneManager.LoadScene(new GameScene(MouseState, entities, gui, sceneManager));

            Time.init();
            base.OnLoad();
        }
        //acab even the memory police
        protected override void OnUnload()
        {
            entities.cleanUp();
            Toolbox.shaders["default"].cleanUp();
            gui.cleanUp();
            sceneManager.Unload();
            base.OnUnload();
        }
        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            sceneManager.Update();
            Time.update();
            Toolbox.camera.update();
            base.OnUpdateFrame(args);
        }
        protected override void OnRenderFrame(FrameEventArgs args)
        {
            sceneManager.Render();
            Context.SwapBuffers();
            base.OnRenderFrame(args);
        }
        

    }
}
