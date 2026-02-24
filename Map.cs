using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace CSProject
{
    internal struct MoveResult
    {
        public Vector3 pos;
        public bool hit;
        public Triangle triangle;
        public MoveResult(Vector3 pos, bool hit, Triangle triangle)
        {
            this.pos = pos;
            this.hit = hit;
            this.triangle = triangle;
        }
    }
    internal class Map
    {
        public MultitextureModel model;
        public MultitextureModel decorations;
        public float scale;
        private EntityManager entities;
        public List<Entity> mapEntities = new List<Entity>();
        public Vector3 startPos;

        public Map(string name, string prefix, string[] textures, string[] decorationTextures, float size, EntityManager entities, Vector3 startPos)
        {
            this.entities = entities;
            Texture[] tx = new Texture[textures.Length];
            Texture[] txDecor = new Texture[decorationTextures.Length];
            for (int i = 0; i < tx.Length; i++)
            {
                tx[i] = new Texture(prefix + textures[i], TextureMinFilter.Linear);
            }
            for (int i = 0; i < txDecor.Length; i++)
            {
                txDecor[i] = new Texture(prefix + decorationTextures[i], TextureMinFilter.Linear);
            }
            decorations = new MultitextureModel(txDecor, OBJLoader.loadOBJ(name + "_decor"));
            model = new MultitextureModel(tx, OBJLoader.loadOBJ(name, true));
            scale = size;
            this.startPos = startPos;
        }

        public MoveResult tryMove(Vector3 pos, Vector3 delta, float rad)
        {
            //Best to be safe, if the model doesn't have triangles loaded you cant move I guess
            if (model.model.triangles == null) return new MoveResult(pos, false, new Triangle());

            bool hasCollided = true;
            int iterations = 0;
            Vector3 finalPosition = pos+delta;
            Triangle lastTriangle = new Triangle();
            while(hasCollided && iterations < 10)
            {
                iterations++;
                hasCollided = false;
                /*foreach (Entity entity in entities.entities)
                {
                    if (entity.hasCollisions)
                    {
                        if(Vector3.Distance(entity.position,finalPosition) <= 2f)
                        {
                            Vector3 pushVec = (entity.position - finalPosition) * -0.1f;
                            pushVec.Y = 0;
                            finalPosition += pushVec;
                        }
                    }
                }*/
                foreach (Triangle triangle in model.model.triangles)
                {
                    Vector3 closestPoint = Collision.ClosestPointOnTriangle(finalPosition, triangle, scale);
                    float dist = (finalPosition - closestPoint).Length;
                    if (dist < rad)
                    {
                        hasCollided = true;
                        Vector3 triNormal = getNormal(triangle);

                        finalPosition += triNormal * (rad - dist + 0.001f);
                        lastTriangle = triangle;
                    }
                }
                
            }
            if (iterations >= 10) finalPosition = pos;
            return new MoveResult(finalPosition, iterations > 1, lastTriangle);
        }
        public Vector3 tryMoveRay(Vector3 pos, Vector3 dir, float dist)
        {
            if (model.model.triangles == null) return pos;
            Vector3 closestPoint = Vector3.PositiveInfinity;
            float closestDist = 0;
            bool hit = false;
            foreach (Triangle triangle in model.model.triangles)
            {
                Vector3 hitPoint = Vector3.Zero;
                if(Collision.Intersects(pos, dir, triangle, out hitPoint, scale))
                {
                    float tDist = Vector3.Distance(hitPoint, pos);
                    if (tDist < closestDist || !hit)
                    {
                        closestDist = tDist;
                        closestPoint = hitPoint;
                    }
                    hit = true;
                }
            }
            if (hit)
            {
                if (closestDist < dist*1.1f)
                {
                    return pos+dir*(closestDist*0.9f);
                }
            }
            return pos + dir * dist;
        }
        /*
        public MoveResult tryMove(Vector3 pos, Vector3 delta, Triangle lastHit, float rad)
        {
            //Best to be safe, if the model doesn't have triangles loaded you cant move I guess
            if (model.model.triangles == null) return new MoveResult(pos, false, new Triangle());

            //The players desired position
            Vector3 finalPosition = pos + delta;
            //Did we collide with something?
            bool didCollision = false;
            //What did we collide with?
            Triangle collidedTriangle = new Triangle();
            //Closest collision
            float closestDist = 9999f;
            //How many triangles did we collide with?
            int numCollisions = 0;
            //Location of the closest collision
            Vector3 closestHitPoint = new Vector3();
            //All the triangles we are intersecting
            List<Triangle> collisions = new List<Triangle>();

            //Big loop for all triangles in the map
            foreach (Triangle triangle in model.model.triangles)
            {
                //Find the closest point on the triangle to the sphere's origin
                Vector3 closestPoint = Collision.ClosestPointOnTriangle(finalPosition, triangle, scale);
                float distance = (closestPoint - finalPosition).Length;
                
                //Is the sphere intersecting with the triangle?
                if (distance < rad)
                {
                    //Check if a triangle with the same normal vector is already in the list
                    bool isDuplicate = false;
                    for(int i = 0; i < collisions.Count; i++)
                    {
                        Triangle triangle2 = collisions[i];
                        if (getNormal(triangle2).Equals(getNormal(triangle)))
                        {
                            isDuplicate = true;
                            break;
                        }
                    }
                    //If not, add it to the list of triangles we are colliding with
                    if (!isDuplicate)
                    {
                        numCollisions++;
                        collisions.Add(triangle);
                    }
                    //If this is the closest collision yet, update the variables
                    if(distance < closestDist)
                    {
                        closestHitPoint = closestPoint;
                        closestDist = distance;
                        collidedTriangle = triangle;
                    }
                    
                }
            }
            //We collided with something?
            if(closestDist < rad)
            {
                //Prioritise the last triangle we collided with
                if (collisions.Contains(lastHit))
                {
                    collidedTriangle = lastHit;
                }
                didCollision = true;

                //Get the triangles normal
                Vector3 triangleNormal = getNormal(collidedTriangle);

                //Figure out a vector for sliding across the triangle
                Vector3 slideVector = delta - Vector3.Dot(delta, triangleNormal) * triangleNormal;
                Triangle hitTriangle;
                
                //Can we can slide without colliding?
                if (!sphereHitsMap(pos + slideVector, out hitTriangle, rad))
                {
                    //Do the slide!
                    finalPosition = pos + slideVector;
                }else if (!sphereHitsMap(pos + slideVector + new Vector3(0,0.02f,0), out hitTriangle, rad))
                {
                    finalPosition = pos + slideVector + new Vector3(0, 0.02f, 0);
                }
                else
                {
                    //Stay still
                    finalPosition = pos;
                }
                //Is it a slope?
                if (triangleNormal.Y > 0.8f && delta.Y==0)
                {
                    //finalPosition = MovePointToSphereSurface(pos + delta, closestHitPoint, rad);
                    //Move up so we can climb it
                    finalPosition = new Vector3(pos.X + delta.X, closestHitPoint.Y+rad, pos.Z + delta.Z);
                }
            }
            return new MoveResult(finalPosition, didCollision, collidedTriangle);
        }*/

        public Vector3 MovePointToSphereSurface(Vector3 center, Vector3 point, float radius)
        {
            // Step 1: Calculate the direction vector from the center to the point
            Vector3 direction = point - center;

            // Step 2: Normalize the direction vector (unit vector)
            Vector3 normalizedDirection = direction.Normalized();

            // Step 3: Scale the normalized vector by the radius of the sphere
            Vector3 surfacePoint = center + normalizedDirection * radius;

            // Now surfacePoint is the position of the point on the surface of the sphere
            return surfacePoint;
        }

        //Get the normal of a triangle
        private Vector3 getNormal(Triangle tri)
        {
            return Vector3.Cross(tri.v2 - tri.v1, tri.v3 - tri.v1).Normalized();
        }
        //Does a sphere hit the map? Also outputs the triangle that it hit.
        //          See tryMove for more info on how this works
        public bool sphereHitsMap(Vector3 pos, out Triangle hitTriangle, float rad)
        {
            hitTriangle = new Triangle();
            if (model.model.triangles == null) return false;

            foreach (Triangle triangle in model.model.triangles)
            {
                Vector3 closestPoint = Collision.ClosestPointOnTriangle(pos, triangle, scale);
                float distance = (closestPoint - pos).Length;

                if (distance <= rad)
                {
                    hitTriangle = triangle;
                    return true;
                }
            }
            return false;
        }
        //This function is more helpful to figure out if the player is on the ground.
        public MoveResult sphereHitsMap(Vector3 pos, float rad, bool isFloor)
        {
            if (model.model.triangles == null) return new MoveResult();

            foreach (Triangle triangle in model.model.triangles)
            {
                Vector3 closestPoint = Collision.ClosestPointOnTriangle(pos, triangle, scale);
                float distance = (closestPoint - pos).Length;

                if (distance <= rad && (isFloor ? getNormal(triangle).Y > 0.8f : true))
                {
                    return new MoveResult(closestPoint, true, triangle);
                }
            }
            return new MoveResult(pos, false, new Triangle());
        }
    }
}
