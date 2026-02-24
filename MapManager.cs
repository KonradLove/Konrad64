using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSProject.scenes;
using CSProject.shaders;
using OpenTK.Mathematics;

namespace CSProject
{
    internal class MapManager
    {
        public Map map;
        private MapShader shader;
        private EntityManager entities;
        public MapManager(Map map, MapShader shader, EntityManager entities)
        {
            this.map = map;
            this.shader = shader;
            this.entities = entities;
        }
        public void ChangeMap(Map map)
        {
            foreach (Entity entity in this.map.mapEntities)
            {
                entities.entities.Remove(entity);
            }
            foreach (Entity entity in map.mapEntities)
            {
                entity.Init(entities);
                entities.entities.Add(entity);
            }
            this.map = map;
        }
        public static Map LoadMap(string mapName, EntityManager entities, SceneManager sceneManager)
        {
            string mapFile = File.ReadAllText("./res/maps/" + mapName + ".map");
            string[] mapLines = mapFile.Split('\n');
            string[] playerPos = mapLines[4].Split(" ");
            Map map = new Map(mapLines[0], mapLines[0] + "/", mapLines[2].Split(','), mapLines[3].Split(','), float.Parse(mapLines[1]), entities, new Vector3(float.Parse(playerPos[0]), float.Parse(playerPos[1]), float.Parse(playerPos[2])));

            for (int line = 5; line < mapLines.Length; line++)
            {
                string cLine = mapLines[line];
                if (cLine == "") continue;
                string[] args = cLine.Split(" ");
                string type = args[9];
                Vector3 position = new Vector3(float.Parse(args[0]), float.Parse(args[1]), float.Parse(args[2]));
                Vector3 scale = new Vector3(float.Parse(args[3]), float.Parse(args[4]), float.Parse(args[5]));
                Vector3 rotation = new Vector3(float.Parse(args[6]), float.Parse(args[7]), float.Parse(args[8]));
                string[] parameterList = args[10].Split(",");
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                foreach (string parameter in parameterList)
                {
                    string[] par = parameter.Split("=");
                    parameters.Add(par[0], par[1]);
                }
                Entity? entity = null;
                switch (type)
                {
                    case "door":
                        entity = new entities.Door(position, sceneManager, parameters["destination"]);
                        entity.rotation = rotation;
                        break;
                }
                if(entity != null)
                {
                    map.mapEntities.Add(entity);
                }
            }
            return map;
        }
        public void Render()
        {
            shader.bind();
            shader.currentMap = map;
            shader.uploadUniforms();
            map.model.Bind();
            map.model.Render();
            map.model.Unbind();
            map.decorations.Bind();
            map.decorations.Render();
            map.decorations.Unbind();
            shader.unbind();
        }
        public void cleanUp()
        {
            shader.cleanUp();
        }
    }
}
