using CSProject.entities;
using CSProject.gui;
using CSProject.shaders;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;

using static OpenTK.Graphics.OpenGL.GL;
using OpenTK.Graphics.OpenGL;
using SFML.Window;
using OpenTK.Windowing.Common;
using CSProject.particles;

namespace CSProject.scenes
{
    internal class GameScene : Scene
    {
        public DefaultShader defaultShader;

        ParticleSystem smokeParticles;
        public MapManager mapManager;

        Skybox skybox;

        public Camera camera;
        public Player player;
        public GUIDialogue dialogueManager;
        public TransitionManager transitionManager;
        public GUIObject interactObj;
        public GUIObject healthObj;
        private MouseState mouse;

        private WaterShader waterShader;
        private Texture dudvMap;

        GUIText coinsText, papersText, livesText;

        public GameScene(MouseState mouse, EntityManager entityManager, GUIManager guiManager, SceneManager sceneManager) : base(entityManager, guiManager, sceneManager)
        {
            this.mouse = mouse;
        }
        public override void Start()
        {
            MainWindow.instance.CursorState = CursorState.Grabbed;
            camera = Toolbox.camera;
            defaultShader = (DefaultShader)Toolbox.shaders["default"];
            mapManager = new MapManager(Toolbox.maps["castle"], new MapShader(camera), entityManager);

            //mapManager = new MapManager(new Map("Bobomb", "bobomb/", new string[] { "12436720_c", "6B2D96F_c", "359289F2_c", "10E99677_c", "3F485258_c", "C1DF883_c", "3D49A9D5_c", "6C631877_c", "1B46C8C_c", "1FAAE88D_c", "6B1A233B_c", "6E3A21B_c", "41A41EE3_c", "574B138E_c" }, new string[] { "4020CDFE_c", "275F399C_c" }, 25f), new MapShader(camera));

            TexturedModel enemyModel = new TexturedModel(OBJLoader.loadOBJ("TestEnemy"), new Texture("entities/Face1", TextureMinFilter.Linear));
            dialogueManager = (GUIDialogue)guiManager.Add(new GUIDialogue());
            player = (Player)entityManager.addEntity(new Player(new Vector3(-30, 0, 0), Toolbox.models["player"], camera, mouse, mapManager));

            dudvMap = Toolbox.textures["dudv"];
            waterShader = (WaterShader)Toolbox.shaders["water"];

            //Toolbox.maps["castle"].mapEntities.Add(new Entity(new Vector3(-30, 7, 10), new Vector3(8, 6, 7), new TexturedModel(OBJLoader.loadOBJ("Frame"), new Texture("entities/wood", TextureMinFilter.Linear))));
            //Toolbox.maps["castle"].mapEntities.Add(new TestEnemy(new Vector3(-30, 0, 10), enemyModel, player, mapManager.map));

            transitionManager = new TransitionManager(mapManager, player);
            interactObj = guiManager.Add(new GUIObject(new Vector2(3.7f, 3.5f), new Vector2(0.4f), new Texture("gui/Interact", TextureMinFilter.Nearest)));

            healthObj = guiManager.Add(new GUIObject(new Vector2(2.5f, 3.2f), new Vector2(0.4f), new Texture("gui/health", TextureMinFilter.Nearest), 4));

            //Toolbox.maps["castle"].mapEntities.Add(new Door(new Vector3(-60, 0, 0), player, interactObj, transitionManager, Toolbox.maps["castleinterior"]));
            Toolbox.maps["castle"].mapEntities.Add(new Whiteboard(new Vector3(-30, 7, 10), player, transitionManager, Toolbox.maps["bobomb"], interactObj));
            //Toolbox.maps["castle"].mapEntities.Add(new SignEntity(new Vector3(-30, 0, 0), Toolbox.dialogues["Help"], dialogueManager, player, interactObj));
            //Toolbox.maps["castle"].mapEntities.Add(new SignEntity(new Vector3(-30, 0, -10), Toolbox.dialogues["Bowser"], dialogueManager, player, interactObj));

            smokeParticles = new ParticleSystem(new Vector3(0, 0, 0), Toolbox.particleTemplates["smoke"] );
            entityManager.addEntity(smokeParticles);
            Random random = new Random();
            for (int i = 0; i < 30; i++)
            {
                Toolbox.maps["bobomb"].mapEntities.Add(new TestEnemy(new Vector3(-30 + (float)(random.NextDouble() * 50f), 40 + (float)(random.NextDouble() * 50f), (float)(random.NextDouble() * 50f)), enemyModel, player, Toolbox.maps["bobomb"]));
            }

            mapManager.ChangeMap(Toolbox.maps["castle"]);
            skybox = new Skybox("BlueSky", camera, OBJLoader.loadOBJ("Cube"));

            livesText = (GUIText)guiManager.Add(new GUIText(new Vector2(-3.3f, 3.3f), 0.3f, Fonts.FONT_LARGE, "@X0"));
            coinsText = (GUIText)guiManager.Add(new GUIText(new Vector2(-1.6f, 3.3f), 0.3f, Fonts.FONT_LARGE, "$X0"));
            papersText = (GUIText)guiManager.Add(new GUIText(new Vector2(-0, 3.3f), 0.3f, Fonts.FONT_LARGE, "^X0"));

            entityManager.addEntity(new Coin(new Vector3(-50, 2f, 0), player));
        }

        int lastLives, lastCoins, lastPapers;
        
        public override void OnClose()
        {
            //entityManager.cleanUp();
            //defaultShader.cleanUp();
            skybox.cleanUp();
            //guiManager.cleanUp();
            mapManager.cleanUp();
        }
        public override void Update()
        {
            interactObj.visible = false;
            if (!dialogueManager.visible)
                entityManager.tickAll();
            camera.update();
            transitionManager.Update();
            guiManager.Update();
            smokeParticles.emitting = (smokeParticles.position - player.position).Length > 0.1f;
            smokeParticles.position = player.position;

            if (lastLives != PlayerData.LIVES)
            {
                lastLives = PlayerData.LIVES;
                livesText.Text = "@X" + lastLives;
            }if(lastCoins != PlayerData.COINS)
            {
                lastCoins = PlayerData.COINS;
                coinsText.Text = "$X" + lastCoins;
            }if (lastPapers != PlayerData.PAPERS)
            {
                lastPapers = PlayerData.PAPERS;
                papersText.Text = "^X" + lastPapers;
            }
            if(player.Health < 1)
            {
                sceneManager.LoadScene(new GameOverScene(mouse, entityManager, guiManager, sceneManager));
            }
            healthObj.curSprite = 4 - player.Health;
        }
        public override void Render()
        {
            Clear(ClearBufferMask.DepthBufferBit);
            entityManager.render();

            mapManager.Render();

            waterShader.bind();
            dudvMap.bind(TextureUnit.Texture0);
            skybox.cubemap.Bind(TextureUnit.Texture1);
            Toolbox.waterTile.Bind();
            waterShader.position = new Vector3(-30,-2,10);
            waterShader.scale = Vector3.One;
            waterShader.uploadUniforms();
            Toolbox.waterTile.Render();
            Toolbox.waterTile.Unbind();
            dudvMap.unbind(TextureUnit.Texture0);
            skybox.cubemap.Unbind(TextureUnit.Texture1);
            waterShader.unbind();


            Disable(EnableCap.CullFace);
            skybox.Render();
            Enable(EnableCap.CullFace);

            guiManager.Render();

            transitionManager.Render();

        }
    }
}
