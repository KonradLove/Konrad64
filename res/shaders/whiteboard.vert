#version 330 core

layout (location = 0) in vec3 aPosition;    //Vertex position
layout (location = 1) in vec3 aNormal;      //Normal direction
layout (location = 2) in vec2 aTexCoord;    //Texture Coordinate

out vec2 vTexCoord;
out vec3 vNormal;
out float bright;

uniform float time;
uniform float blendEffect;
uniform mat4 model;                         //Transformation matrix
uniform mat4 projection;                    //Projection matrix
uniform mat4 view;                          //View Matrix

void main(){
    vTexCoord = aTexCoord; //Allow for interpolation
    vNormal = aNormal;
    //Transform the vertex position by the transformation matrix
    mat4 mvp = projection * view * model;
    vec3 newPos = aPosition;
    vec2 newCoords = vTexCoord;
    newCoords-=0.5;
    newPos.z=((sin(time*4.0+newCoords.y*newCoords.y*32.0)*sin(time*4.0+newCoords.x*newCoords.x*32.0)+1.0)/4.0+0.5) * blendEffect;
    bright = newPos.z;
    newPos.z-=blendEffect;
    gl_Position = mvp * vec4(newPos,1.0);
}