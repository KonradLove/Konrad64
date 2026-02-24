#version 330 core

layout (location = 0) in vec2 aPosition;    //Vertex position

out vec2 vTexCoord;
//out vec3 vNormal;

uniform int size;

uniform mat4 model;                         //Transformation matrix
uniform mat4 projection;                    //Projection matrix
uniform mat4 view;                          //View Matrix

uniform float time;

void main(){
    vTexCoord = aPosition/vec2(float(size),float(size)); //Allow for interpolation
    //vNormal = aNormal;
    //Transform the vertex position by the transformation matrix
    mat4 mvp = projection * view * model;
    gl_Position = mvp * vec4(aPosition.x*20.0,sin(aPosition.x*10.0+time*4.0)/3.0,aPosition.y*20.0,1.0);
}