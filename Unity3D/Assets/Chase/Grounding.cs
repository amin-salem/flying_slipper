using UnityEngine;
namespace Tehran {
// Reusable two-bone solver. Pole directions are in street space, with +Z up the alley.
public sealed class Grounding {
    readonly Transform thigh,shin,ankle,root;
    readonly Quaternion flat;
    readonly float toe,heel,sole;
    readonly int actor,side;
    public Grounding(Cast rig,int actor,int side){
        this.actor=actor;this.side=side;
        root=rig.Root;
        thigh=rig["Leg"+side];shin=rig[(actor==0?"Calf":"Shin")+side];ankle=rig["Foot"+side];
        flat=Quaternion.Inverse(root.rotation)*ankle.rotation;
        float scale=actor==1?.00212f:.00227f;
        sole=actor==0?.166f:68*scale;
        toe=actor==0?.246f:126*scale;
        heel=actor==0?.094f:66*scale;
    }
    public void Place(Vector3 target,Quaternion shoe,Vector3 pole,float weight){
        if(weight<=.0001f)return;
        Vector3 start=thigh.position;
        var axis=Vector3.Lerp(ankle.position,target,weight)-start;
        float a=Vector3.Distance(start,shin.position),b=Vector3.Distance(shin.position,ankle.position);
        if(axis.sqrMagnitude<1e-8f||a<.001f||b<.001f)return;
        float length=Mathf.Clamp(axis.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);
        axis.Normalize();
        var bend=Vector3.ProjectOnPlane(pole,axis);
        if(bend.sqrMagnitude<1e-6f)bend=Vector3.ProjectOnPlane(Vector3.up,axis);
        float forward=(length*length+a*a-b*b)/(2*length);
        float height=Mathf.Sqrt(Mathf.Max(0,a*a-forward*forward));
        var knee=axis*forward+bend.normalized*height;
        var rotation=Quaternion.Slerp(ankle.rotation,shoe,weight);
        thigh.rotation=Quaternion.FromToRotation(shin.position-start,knee)*thigh.rotation;
        shin.rotation=Quaternion.FromToRotation(ankle.position-shin.position,start+axis*length-shin.position)*shin.rotation;
        ankle.rotation=rotation;
    }
    public void Track(double distance,float phase,float speed,float rate,float weight,float extraHeight,float crouch=0,float skating=0){
        if(weight<.0001f)return;
        var stride=Motion.Step(phase,speed,rate,actor);
        float offset=Mathf.Lerp(stride.Reach,.11f*side,skating);
        float reach=Mathf.Lerp(offset,side>0?.375f:.064f,crouch);
        float pitch=Mathf.Lerp(stride.Pitch*(1-skating),side>0?-23:0,crouch);
        float lateral=(actor==0?.087f:actor==1?.175f:.205f)+.024f*(1-stride.Contact)*stride.Lift*6;
        lateral+=skating*.05f+crouch*.05f;
        // Rotate around the heel on arrival and the ball of the foot on push-off.
        // Fade the pivot offset out as the shoe clears the surface.
        float roll=pitch*Mathf.Deg2Rad;
        float pivot=pitch>=0?toe:-heel;
        float anchor=1-Motion.Ease(0,.085f,stride.Lift);
        reach+=(pivot*(1-Mathf.Cos(roll))+sole*Mathf.Sin(roll))*anchor*(1-crouch)*(1-skating);
        float slope=Mathf.Atan(Motion.Slope(distance+reach))*Mathf.Rad2Deg;
        float angle=pitch-slope;
        float rad=angle*Mathf.Deg2Rad;
        float y=Mathf.Cos(rad)*sole;
        double near=distance+reach;
        float front=Course.Floor(near+toe*Mathf.Cos(rad)-sole*Mathf.Sin(rad))+toe*Mathf.Sin(rad);
        float back=Course.Floor(near-heel*Mathf.Cos(rad)-sole*Mathf.Sin(rad))-heel*Mathf.Sin(rad);
        y+=Mathf.Max(front,back)+stride.Lift*(1-crouch)*(1-skating)+extraHeight;
        var target=new Vector3(root.position.x-side*lateral,y,root.position.z+reach);
        var orientation=Quaternion.Euler(angle,-side*(4+skating*10),0)*Quaternion.Euler(0,180,0)*flat;
        Place(target,orientation,new Vector3(-side*(.14f+crouch*.68f),.1f,1),weight);
    }
}
}
