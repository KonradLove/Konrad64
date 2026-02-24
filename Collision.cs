using OpenTK.Mathematics;
using System.Drawing;

namespace CSProject
{
    class Collision
    {
        // Method to find the closest point on a triangle to a point (sphere center in this case)
        public static Vector3 ClosestPointOnTriangle(Vector3 point, Triangle triangle, float scale)
        {
            Vector3 a = triangle.v1 * scale;
            Vector3 b = triangle.v2 * scale;
            Vector3 c = triangle.v3 * scale;
            // Vectors from triangle vertices to the point
            Vector3 ab = b - a;
            Vector3 ac = c - a;
            Vector3 ap = point - a;

            // Compute the dot products for the plane projection
            float d1 = Vector3.Dot(ab, ap); // Distance from A to projected point on AB
            float d2 = Vector3.Dot(ac, ap); // Distance from A to projected point on AC

            // If the point projects outside the triangle region A, return A
            if (d1 <= 0.0f && d2 <= 0.0f) return a;

            // Check if the point is outside region B
            Vector3 bp = point - b;
            float d3 = Vector3.Dot(ab, bp);
            float d4 = Vector3.Dot(ac, bp);
            if (d3 >= 0.0f && d4 <= d3) return b;

            // Check if the point is outside region C
            Vector3 cp = point - c;
            float d5 = Vector3.Dot(ab, cp);
            float d6 = Vector3.Dot(ac, cp);
            if (d6 >= 0.0f && d5 <= d6) return c;

            // Check if the point is in the region of edge AB
            float vc = d1 * d4 - d3 * d2;
            if (vc <= 0.0f && d1 >= 0.0f && d3 <= 0.0f)
            {
                float t = d1 / (d1 - d3);
                return a + t * ab; // Project onto AB
            }

            // Check if the point is in the region of edge AC
            float vb = d5 * d2 - d1 * d6;
            if (vb <= 0.0f && d2 >= 0.0f && d6 <= 0.0f)
            {
                float t = d2 / (d2 - d6);
                return a + t * ac; // Project onto AC
            }

            // Check if the point is in the region of edge BC
            float va = d3 * d6 - d5 * d4;
            if (va <= 0.0f && (d4 - d3) >= 0.0f && (d6 - d5) <= 0.0f)
            {
                float t = (d4 - d3) / ((d4 - d3) + (d6 - d5));
                return b + t * (c - b); // Project onto BC
            }

            // The point is inside the triangle region, so return the projection onto the triangle's plane
            float denom = 1.0f / (va + vb + vc);
            float v = vb * denom;
            float w = vc * denom;
            return a + ab * v + ac * w; // Point inside the triangle
        }

        public static bool Intersects(Vector3 rayOrigin, Vector3 rayDirection,Triangle triangle,out Vector3 intersectionPoint, float scale)
        {
            Vector3 v0 = triangle.v1 * scale;
            Vector3 v1 = triangle.v2 * scale;
            Vector3 v2 = triangle.v3 * scale;

            intersectionPoint = Vector3.Zero;

            // Calculate the two edge vectors of the triangle
            Vector3 edge1 = v1 - v0;
            Vector3 edge2 = v2 - v0;

            // Begin calculating determinant - also used to calculate the u parameter
            Vector3 h = Vector3.Cross(rayDirection, edge2);
            float a = Vector3.Dot(edge1, h);

            // Check if the ray is parallel to the triangle
            if (Math.Abs(a) < 1e-8)
            {
                return false;
            }

            float f = 1.0f / a;
            Vector3 s = rayOrigin - v0;
            float u = f * Vector3.Dot(s, h);

            // Check if the intersection lies within the triangle
            if (u < 0.0f || u > 1.0f)
            {
                return false;
            }

            Vector3 q = Vector3.Cross(s, edge1);
            float v = f * Vector3.Dot(rayDirection, q);

            // Check if the intersection lies within the triangle
            if (v < 0.0f || u + v > 1.0f)
            {
                return false;
            }

            // Calculate the distance to the intersection point
            float t = f * Vector3.Dot(edge2, q);

            // If t is less than 0, the intersection point is behind the ray origin
            if (t > 1e-8)
            {
                intersectionPoint = rayOrigin + rayDirection * t;
                return true;
            }

            return false;
        }
    }
}
