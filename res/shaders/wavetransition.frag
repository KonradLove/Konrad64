#version 420 core

in vec2 textureCoords;

out vec4 outputColor;

uniform float blend;
uniform float time;

void main(){
    vec2 newCoords = textureCoords-0.5;
    newCoords.x += sin(time+textureCoords.y*4.0)/4.0;
    float moveNorm = (sin(time*4.0+newCoords.y*newCoords.y*32.0)*sin(time*4.0+newCoords.x*newCoords.x*32.0)+1.0)/2.0;
    float move = ((sin(time*4.0+newCoords.y*newCoords.y*32.0)*sin(time*4.0+newCoords.x*newCoords.x*32.0)+1.0)/4.0+0.5);
    outputColor = vec4((sin(time)+1.0)/6.0,move,abs(sin(time)),1.0);
    if(blend < moveNorm) outputColor.a=blend/2.0;
    else if(blend>=1.0) ;
    //else if(abs(blend-moveNorm)<0.05) outputColor = vec4(0.0,textureCoords.x,textureCoords.y,1.0);
    
}