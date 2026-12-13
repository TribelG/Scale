using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public static class AcidBreakup
{
    const int N=12;
    static readonly Vector3Int[] Directions={Vector3Int.right,Vector3Int.left,Vector3Int.up,Vector3Int.down,Vector3Int.forward,Vector3Int.back};
    public static IEnumerator Run(InteractableCube item,Material fragments,Action finished)
    {
        item.IsDissolving=true;var camera=UnityEngine.Object.FindFirstObjectByType<Camera>();if(camera)camera.ReleaseItem(item);
        item.Body.isKinematic=true;item.Body.useGravity=false;
        var filter=item.GetComponentInChildren<MeshFilter>();var renderers=item.GetComponentsInChildren<Renderer>();var colliders=item.GetComponentsInChildren<Collider>();
        if(!filter){item.IsDissolving=false;finished();yield break;}
        var original=filter.sharedMesh;var mesh=new Mesh{name="Eroding cube"};filter.sharedMesh=mesh;
        var removed=new bool[N*N*N];var order=new List<int>();for(int i=0;i<removed.Length;i++)order.Add(i);
        // Scramble the cells so the exposed faces visibly crumble immediately.
        for(int i=order.Count-1;i>0;i--){int j=UnityEngine.Random.Range(0,i+1);int v=order[i];order[i]=order[j];order[j]=v;}
        var bounds=original.bounds;var size=bounds.size/N;Rebuild(mesh,removed,bounds);
        foreach(var c in colliders)c.enabled=false;
        var effect=new GameObject("Atom fragments");var ps=effect.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main;main.loop=false;main.simulationSpace=ParticleSystemSimulationSpace.World;main.startLifetime=new ParticleSystem.MinMaxCurve(1.2f,2.4f);main.startSize=new ParticleSystem.MinMaxCurve(.025f,.09f);main.maxParticles=700;main.gravityModifier=-.04f;
        var emission=ps.emission;emission.enabled=false;var shape=ps.shape;shape.enabled=false;
        var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Mesh;renderer.mesh=original;renderer.sharedMaterial=fragments;
        var shrink=ps.sizeOverLifetime;shrink.enabled=true;shrink.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));
        var colors=ps.colorOverLifetime;colors.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(new Color(.8f,.9f,.7f),0),new GradientColorKey(new Color(.25f,.6f,.06f),1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});colors.color=gradient;
        ps.Play();int count=0;float time=0,nextMesh=0;Vector3 origin=item.transform.position;
        while(time<3.6f&&item){time+=Time.deltaTime;int goal=Mathf.Min(order.Count,Mathf.CeilToInt(time/3.6f*order.Count));
            while(count<goal){int cell=order[count++];removed[cell]=true;int x=cell%N,y=(cell/N)%N,z=cell/(N*N);Vector3 local=bounds.min+Vector3.Scale(new Vector3(x+.5f,y+.5f,z+.5f),size);
                var p=new ParticleSystem.EmitParams{position=filter.transform.TransformPoint(local),velocity=UnityEngine.Random.insideUnitSphere*.65f+Vector3.up*UnityEngine.Random.Range(.15f,.65f),startColor=UnityEngine.Random.value>.25f?new Color(.75f,.85f,.7f):new Color(.25f,.7f,.06f),startSize=UnityEngine.Random.Range(.035f,.1f)};if(count%2==0)ps.Emit(p,2);}
            if(time>=nextMesh){Rebuild(mesh,removed,bounds);nextMesh=time+.06f;}
            item.transform.position=origin+Vector3.down*(time/3.6f*.25f);yield return null;
        }
        foreach(var r in renderers)if(r)r.enabled=false;UnityEngine.Object.Destroy(effect,3);yield return new WaitForSeconds(3);
        if(item){filter.sharedMesh=original;var recovery=item.GetComponent<CubeRecovery>();if(recovery && recovery.permanent){item.gameObject.SetActive(false);}else{foreach(var r in renderers)if(r)r.enabled=true;item.RestoreSpawn();if(recovery && recovery.outlet){item.transform.SetPositionAndRotation(recovery.outlet.position,recovery.outlet.rotation);item.Body.position=recovery.outlet.position;item.Body.rotation=recovery.outlet.rotation;Debug.Log("CHUTE RELEASE "+item.transform.position);item.Body.linearVelocity=Vector3.down*.5f;}Physics.SyncTransforms();foreach(var c in colliders)if(c)c.enabled=true;}}
        UnityEngine.Object.Destroy(mesh);finished();
    }
    static void Rebuild(Mesh mesh,bool[] removed,Bounds bounds)
    {
        var vertices=new List<Vector3>();var normals=new List<Vector3>();var uvs=new List<Vector2>();var triangles=new List<int>();Vector3 step=bounds.size/N;
        for(int z=0;z<N;z++)for(int y=0;y<N;y++)for(int x=0;x<N;x++){
            if(removed[x+N*y+N*N*z])continue;
            Vector3 center=bounds.min+Vector3.Scale(new Vector3(x+.5f,y+.5f,z+.5f),step);
            foreach(var d in Directions){int xx=x+d.x,yy=y+d.y,zz=z+d.z;if(xx>=0&&xx<N&&yy>=0&&yy<N&&zz>=0&&zz<N&&!removed[xx+N*yy+N*N*zz])continue;
                Vector3 n=d;Vector3 u=Mathf.Abs(n.y)>.5f?Vector3.right:Vector3.Cross(Vector3.up,n);Vector3 v=Vector3.Cross(n,u);Vector3 a=Vector3.Scale(u,step)*.5f,b=Vector3.Scale(v,step)*.5f,c=center+Vector3.Scale(n,step)*.5f;int index=vertices.Count;
                foreach(var p in new[]{c-a-b,c+a-b,c+a+b,c-a+b}){vertices.Add(p);normals.Add(n);Vector3 f=new Vector3((p.x-bounds.min.x)/bounds.size.x,(p.y-bounds.min.y)/bounds.size.y,(p.z-bounds.min.z)/bounds.size.z);uvs.Add(Mathf.Abs(n.y)>.5f?new Vector2(f.x,f.z):Mathf.Abs(n.x)>.5f?new Vector2(f.z,f.y):new Vector2(f.x,f.y));}
                triangles.AddRange(new[]{index,index+1,index+2,index,index+2,index+3});
            }
        }
        mesh.Clear();mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetUVs(0,uvs);mesh.SetTriangles(triangles,0);mesh.RecalculateBounds();
    }
}



