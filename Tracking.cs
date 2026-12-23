using System;
using System.Drawing;
using System.Collections.Generic;
partial class Engine {
 static readonly string[] Labels={"红色","绿色","白色","方形","星形","圆形","白垩洲","谷地","武陵","炫彩","违禁品"};
 class Parcel {
  public int number,pos,seen,readings,attempts,lastSample; public long time; public bool sent;public double speed=0.18;
  public int[] votes=new int[11];
  public int Best(int mode){int a=mode*3,b=a+1,c=a+2;int best=votes[a]>=votes[b]?a:b;if(votes[c]>votes[best])best=c;
   if(votes[10]>votes[best]&&votes[10]>=votes[9])best=10;else if(votes[9]>votes[best])best=9;
   return votes[best]>=2?best:-1;}
 }
 List<Parcel> parcels=new List<Parcel>();int serial,frameNo,stable;string oldMap;long lastAction=-999,validAt=-999;
 public int queued,readyCount,currentId; public bool fired;
 void Sample(Parcel obj,int modeIndex,bool urgent){
  obj.lastSample=frameNo;obj.attempts++;x=obj.pos;
  int id=Match(x,167,false,out err);
  if(err>43)return;
  if(id==9||id==10){obj.votes[id]++;obj.readings++;return;}
  bool accepted=false;
  for(int j=0;j<3;j++){
   if(valid&&stable>=2&&urgent&&j!=modeIndex&&obj.readings>=3)continue;
   int[] order={3*j,3*j+1,3*j+2};
   string key=Classify(j,order,Labels,id);
   if(key==null)continue;
   int slot="JKL".IndexOf(key);if(slot<0)continue;
   obj.votes[3*j+slot]++;accepted=true;
  }
  if(accepted)obj.readings++;
 }
 public string Step(Bitmap image,long now){
  Analyze(image,true);
  fired=false;currentId=0;frameNo++;queued=readyCount=0;
  stable=valid?(map==oldMap?stable+1:1):0;oldMap=map;
  if(valid)validAt=now;
  parcels.RemoveAll(t=>now-t.time>300);
  if(now-validAt>2700){parcels.Clear();return null;}
  int m=mode=="颜色"?0:mode=="形状"?1:2;
  int end=0,left=0;var visible=new List<Parcel>();
  for(int col=754;col>=0;col--){bool dark=false;
   for(int row=136;row<198;row++){int u=(row*960+col)*3;if(p[u]<88&&p[u+1]<88&&p[u+2]<88){dark=true;break;}}
   if(dark){if(end==0)end=col;left=col;continue;}
   if(end==0||left-col<=7)continue;
   int w=end-left;int cx=(left+end)/2;end=0;if(cx<33||w<44||w>69)continue;
   Parcel obj=null;double nearest=48;
   foreach(var t in parcels){if(t.seen==frameNo||cx<t.pos-9)continue;double dt=now-t.time;
    double dist=Math.Abs(cx-t.pos-t.speed*dt);if(dist<nearest&&cx-t.pos<=Math.Max(28,dt*0.52+10)){nearest=dist;obj=t;}}
   if(obj==null){obj=new Parcel{number=++serial};parcels.Add(obj);}else if(now>obj.time){obj.speed=obj.speed*0.65+0.35*Math.Min(.48,Math.Max(0,(cx-obj.pos)/(double)(now-obj.time)));}
   obj.pos=cx;obj.seen=frameNo;obj.time=now;visible.Add(obj);
  }
  Parcel urgent=null,back=null;int priority=int.MinValue;
  foreach(var obj in visible){if(obj.sent)continue;queued++;
   bool incomplete=obj.Best(0)<0||obj.Best(1)<0||obj.Best(2)<0;
   bool unknown=valid?obj.Best(m)<0:incomplete;
   if(urgent==null&&obj.pos>=360&&unknown){urgent=obj;continue;}
   if(!unknown&&obj.readings>=6&&(!incomplete||obj.attempts>=16))continue;
   int score=frameNo-obj.lastSample+(unknown?5:0)+obj.pos/160;
   if(score>priority){priority=score;back=obj;}
  }
  if(urgent!=null)Sample(urgent,m,true);
  if(back!=null)Sample(back,m,false);
  foreach(var obj in visible)if(!obj.sent&&obj.Best(m)>=0)readyCount++;
  x=0;desc="等待物品";if(!valid)return null;
  foreach(var t in visible){if(t.sent)continue;x=t.pos;currentId=t.number;int attr=t.Best(m);
   if(attr<0){desc="预识别中";return null;}desc=Labels[attr];string key;
   if(attr==10)key="Space";else if(attr==9)key="J";else{int i=Array.IndexOf(map.Split(new[]{"  "},StringSplitOptions.RemoveEmptyEntries),desc);if(i<0)return null;key="JKL"[i].ToString();}
   if(stable>=2&&x>=510&&x<=732&&now-lastAction>=175){t.sent=true;lastAction=now;fired=true;}
   return key;
  }return null;
 }
}
