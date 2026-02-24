using CSProject.gui;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;
using System.Text.Json.Serialization;
using System.Text.Json;
using CSProject.shaders;
using CSProject.particles;

namespace CSProject
{
    internal class Toolbox
    {
        public static Dictionary<string, IRenderable> models = new Dictionary<string, IRenderable>();
        public static Dictionary<string, Dialogue> dialogues = new Dictionary<string, Dialogue>();
        public static Dictionary<string, ShaderProgram> shaders = new Dictionary<string, ShaderProgram>();
        public static Dictionary<string, Map> maps = new Dictionary<string, Map>();
        public static Dictionary<string, Texture> textures = new Dictionary<string, Texture>();
        public static Dictionary<string, ParticleTemplate> particleTemplates = new Dictionary<string, ParticleTemplate>();
        public static Camera camera;
        public static RawModel square;
        public static SimpleModel waterTile;
        public static void initToolbox()
        {
            waterTile = createWaterTile(64);

            square = Loader.loadToVAO(new float[] { -1, 1, -1, -1, 1, 1, 1, -1 }, 2);
            shaders.Add("particle", new ParticleShader(camera));
            models.Add("whiteboard", new TexturedModel(OBJLoader.loadOBJ("Whiteboard"), new Texture("entities/Whiteboard", TextureMinFilter.Linear)));
            models.Add("player", new TexturedModel(OBJLoader.loadOBJ("Player"), new Texture("Player/Body", TextureMinFilter.Nearest)));
            models.Add("playerhead", new TexturedModel(OBJLoader.loadOBJ("PlayerHead"), new Texture("Player/Body", TextureMinFilter.Nearest)));
            models.Add("sign", new MultitextureModel(new Texture[] { new Texture("entities/wood", TextureMinFilter.Linear), new Texture("entities/sign", TextureMinFilter.Linear) }, OBJLoader.loadOBJ("sign")));
            models.Add("door", new MultitextureModel(new Texture[] { new Texture("entities/door", TextureMinFilter.Linear), new Texture("entities/doorknob", TextureMinFilter.Linear)}, OBJLoader.loadOBJ("Door")));
            models.Add("doorframe", new TexturedModel(OBJLoader.loadOBJ("DoorFrame"), new Texture("entities/door", TextureMinFilter.Linear)));
            models.Add("coin", new TexturedModel(OBJLoader.loadOBJ("Coin"), new Texture("entities/Gold", TextureMinFilter.Linear)));

            particleTemplates.Add("smoke", new ParticleTemplate(100, Vector3.UnitY * 2f, 0.4f, 0.025f, 1, 3f, false, new Texture("particles/Smoke", TextureMinFilter.Nearest), 8, true, 0f, 0.5f, 0f));
            particleTemplates.Add("kill", new ParticleTemplate(6, Vector3.UnitY * 4f, 2f, 0f, 20, 1f, true, new Texture("particles/Kill", TextureMinFilter.Nearest), 1, true, 0.4f, 0f, -10f));
            particleTemplates.Add("coin", new ParticleTemplate(10, Vector3.UnitY, 1f, 0f, 10, 2f, true, new Texture("particles/Star", TextureMinFilter.Nearest), 1, true, 0.5f, -0.1f, 0f));

            textures.Add("button", new Texture("gui/Button", TextureMinFilter.Nearest));
            textures.Add("dudv", new Texture("water/dudv", TextureMinFilter.Linear));

            loadDialogue("Help");
            loadDialogue("Bowser");
        }
        private static SimpleModel createWaterTile(int size)
        {
            float[] vertices = new float[size*size*2];
            int[] indices = new int[(size-1)*(size-1)*6];
            int vertIndex = 0;
            int iIndex = 0;
            for(int i = 0; i < size; i++)
            {
                for(int j = 0; j < size; j++)
                {
                    int a = vertIndex / 2;
                    vertices[vertIndex++] = i;
                    vertices[vertIndex++] = j;

                    if(i<size-1 && j < size - 1)
                    {
                        indices[iIndex++] = a;
                        indices[iIndex++] = a + 1;
                        indices[iIndex++] = a + size;

                        indices[iIndex++] = a + 1;
                        indices[iIndex++] = a + size + 1;
                        indices[iIndex++] = a + size;
                    }
                }
            }
            return Loader.loadToVAO2D(vertices, indices);

        }
        private static void loadDialogue(string name)
        {
            string title;
            string content="";
            Color4 background;
            Color4 textCol;
            string[] lines = File.ReadAllLines("./res/dialogues/"+name+".talk");
            string[] bLine = lines[0].Split(' ');
            string[] tLine = lines[1].Split(' ');
            background = new Color4(float.Parse(bLine[0]), float.Parse(bLine[1]), float.Parse(bLine[2]), 1f);
            textCol = new Color4(float.Parse(tLine[0]), float.Parse(tLine[1]), float.Parse(tLine[2]), 1f);
            title = lines[2];
            for(int i = 3; i < lines.Length; i++)
            {
                content += lines[i] + "\n";
            }
            content=content.Trim();
            dialogues.Add(name, new Dialogue(title, content, background, textCol));
        }
    }
}
