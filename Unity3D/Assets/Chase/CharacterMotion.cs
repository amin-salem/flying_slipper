using System;

namespace Tehran {
// Coordinates are in the original turnaround sheets, with the origin at top left.
// Evaluate once per painted vertex in the bind pose, never on a skinned frame.
public static class CharacterMotion {
    public readonly struct Detail {
        public readonly float Lid, Brow, Smile, Hair, Cloth, Fold, Lash;
        public Detail(float lid,float brow,float smile,float hair,float cloth,float fold,float lash){
            Lid=lid;Brow=brow;Smile=smile;Hair=hair;Cloth=cloth;Fold=fold;Lash=lash;
        }
    }
    static float Ramp(float x)=>Math.Clamp(x,0f,1f);
    static float Bell(float x,float y)=>(float)Math.Exp(-x*x-y*y);
    public static float Blink(float time,int actor){
        float period=3.63f+actor*.41f;
        float phase=(time+actor*.81f+1.5f)%period;
        // A faster closure than release, staggered across the family.
        float t=Ramp(Math.Min(phase/.064f,(.188f-phase)/.124f));
        return t*t*(3-2*t);
    }
    public static Detail At(int actor,float u,float v,float x,float y,float z){
        bool ali=actor==0,mum=actor==1;
        float pitch=ali?.002f:mum?.00212f:.00227f;
        float px=u*(ali?1774:1536),py=v*(ali?887:1024);
        float row=(ali?850:1000)-y/pitch;
        float lid=0,brow=0,smile=0,lash=0;
        if(z<-.085f&&px<500&&Math.Abs(py-row)<3&&py<260){
            bool left=px<(ali?364:actor==1?293:297);
            float cx=ali?(left?324:403):mum?(left?265:328):(left?262:326);
            float cy=ali?(left?185:171):mum?(left?135:120):100;
            float dx=px-cx,dy=py-cy;
            float rx=ali?30:mum?26:23,ry=ali?26:mum?19:21;
            // Taper at the outer canthus so the upper lid never pulls the painted brow.
            float topEdge=ali?(left?167:151):mum?(left?121:106):84;
            float arch=Math.Min(13,dx*dx*.012f);
            float mask=Ramp((rx+6-Math.Abs(dx))/9)*Ramp((ry+8-dy)/8)
                *Ramp((py-topEdge+8-arch)/7);

            lash=mask*Ramp((ry-Math.Abs(dy))/6);
            lid=(dy-ry*.34f+dx*dx*.003f)*mask*.93f*pitch;
            brow=Bell(dx/24,(dy+ry+11)/10)*pitch*(left?6:3);
            float mx=ali?374:mum?310:296,my=ali?215:mum?169:182;
            smile=Bell((Math.Abs(px-mx)-36)/16,(py-my+(px-mx)*.15f)/12)*pitch*4;
        }
        float hair=ali?Ramp((128-row)/84):!mum&&Math.Abs(x)>.15f?Ramp((172-row)/60):0;
        float top=ali?324:mum?300:276,bottom=ali?509:mum?876:559;
        float cloth=Ramp((row-top)/44)*Ramp((bottom+5-row)/27);
        float fold=cloth*(float)Math.Sin(row*.102f+x*17+z*13)*.0035f;
        return new Detail(lid,brow,smile,hair,cloth,fold,lash);
    }
}
}
