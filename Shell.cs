using System;
using System.Drawing;
using System.Windows.Forms;

partial class Beacon {
 const int Header=40;
 int extraWidth,extraHeight;
 bool settingsOpen;
 Button home,settingsTab,collapse,quit,stopKey;
 Label handle;
 Panel grip;
 OrbSettings settings;
 BeaconOrb orb;
 Color orbColor=Color.FromArgb(72,225,132);
 readonly ToolTip hints=new ToolTip();
 static string PreferenceFile(){
  return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
      "BeaconDesktop","orb-color.txt");
 }
 void LoadColor(){
  try{
   string path=PreferenceFile();
   if(!System.IO.File.Exists(path) || new System.IO.FileInfo(path).Length>16)return;
   string value=System.IO.File.ReadAllText(path).Trim();
   int rgb;
   if(value.Length==6 && Int32.TryParse(value,System.Globalization.NumberStyles.HexNumber,
      System.Globalization.CultureInfo.InvariantCulture,out rgb))
    orbColor=Color.FromArgb(255,Color.FromArgb(rgb));
  }catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
 }
 void SaveColor(Color color){
  orbColor=color;
  try{
   string path=PreferenceFile();
   System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
   System.IO.File.WriteAllText(path,(color.ToArgb()&0xffffff).ToString("X6"));
   settingsTab.Text="Settings";
  }catch(System.IO.IOException){SaveWarning();}catch(UnauthorizedAccessException){SaveWarning();}
 }
 void SaveWarning(){
  settingsTab.Text="Settings *";
  hints.SetToolTip(settingsTab,"Color is available for this session only.");
 }
 void SetupShell(Button stop){
  stopKey=stop;
  LoadColor();
  home=ButtonAt("Player",14,5,78,soft,()=>SelectTab(false),30);
  settingsTab=ButtonAt("Settings",98,5,96,paper,()=>SelectTab(true),30);
  collapse=ButtonAt("Orb",0,5,70,soft,MinimizeToOrb,30);
  quit=ButtonAt("×",0,5,34,paper,Close,30);
  quit.AccessibleName="Close Beacon";
  collapse.AccessibleName="Stop activity and minimize to orb";
  hints.SetToolTip(collapse,"Stop activity and shrink to orb. Click the orb to reopen.");
  hints.SetToolTip(settingsTab,"Stop activity and customize your orb");
  handle=new Label{Cursor=Cursors.SizeAll,TextAlign=ContentAlignment.MiddleCenter,
    ForeColor=muted,Text="•  •  •",AccessibleName="Drag to move"};
  Controls.Add(handle);
  DragSurface(handle,false);DragSurface(task,false);DragSurface(status,false);
  settings=new OrbSettings(scale,orbColor,SaveColor){Visible=false};
  Controls.Add(settings);
  grip=new Panel{Cursor=Cursors.SizeNWSE,BackColor=paper,AccessibleName="Resize"};
  grip.Paint+=(s,e)=>{
   using(var pen=new Pen(muted,Math.Max(1,Px(1))))
    for(int i=5;i<=11;i+=5)e.Graphics.DrawLine(pen,grip.Width-Px(i),grip.Height-Px(2),grip.Width-Px(2),grip.Height-Px(i));
  };
  Controls.Add(grip);DragSurface(grip,true);
  hints.SetToolTip(grip,"Drag to resize. Double-click for the default size.");
  grip.DoubleClick+=(s,e)=>ResizePlayer(Px(510),Px(PanelHeight+Header+12));
  Disposed+=(s,e)=>hints.Dispose();
  ResizePlayer(Px(510),Px(PanelHeight+Header+12));
  UpdateTabStyle();
 }
 void DragSurface(Control target,bool resizing){
  Point start=Point.Empty;Rectangle initial=Rectangle.Empty;
  target.MouseDown+=(s,e)=>{
   if(e.Button!=MouseButtons.Left)return;
   start=Cursor.Position;initial=Bounds;target.Capture=true;
  };
  target.MouseMove+=(s,e)=>{
   if(!target.Capture||e.Button!=MouseButtons.Left||initial.IsEmpty)return;
   Point p=Cursor.Position;
   int dx=p.X-start.X,dy=p.Y-start.Y;
   if(resizing)ResizePlayer(initial.Width+dx,initial.Height+dy);
   else{
    var area=Screen.FromPoint(p).WorkingArea;
    Location=Clamp(new Point(initial.X+dx,initial.Y+dy),area);
   }
  };
  target.MouseUp+=(s,e)=>{target.Capture=false;initial=Rectangle.Empty;};
 }
 Point Clamp(Point pos,Rectangle area){
  return new Point(Math.Max(area.Left,Math.Min(pos.X,area.Right-Width)),
                   Math.Max(area.Top,Math.Min(pos.Y,area.Bottom-Height)));
 }
 void ResizePlayer(int w,int h){
  if(frame!=null || approved!=null)return;
  var area=Screen.FromControl(this).WorkingArea;
  int baseHeight=Px(Header)+Px(PanelHeight);
  extraWidth=Math.Max(0,Math.Min(w,area.Width)-Px(PanelWidth));
  extraHeight=Math.Max(0,Math.Min(h,Math.Min(area.Height-Px(192),Px(410)))-baseHeight);
  SizePanel(Px(PanelHeight));
 }
 void SizePanel(int height){
  int head=Px(Header),w=Px(PanelWidth)+extraWidth;
  int delta=extraHeight, y=head+delta;
  SuspendLayout();
  ClientSize=new Size(w,y+height);
  quit.Left=w-Px(42);collapse.Left=w-Px(118);
  handle.SetBounds(Px(198),0,collapse.Left-Px(202),head);
  stopKey.SetBounds(w-Px(108),head+Px(6),Px(94),Px(32));
  task.SetBounds(Px(90),head+Px(6),w-Px(206),Px(32));
  status.SetBounds(Px(90),head+Px(38),w-Px(104),Px(54)+delta);
  status.TextAlign=ContentAlignment.MiddleLeft;
  tools[1].Top=head+Px(14)+delta/2;
  tools[0].Location=new Point(w-Px(108),y+Px(94));
  prompt.SetBounds(Px(30),y+Px(113)-prompt.PreferredHeight/2,w-Px(161),prompt.PreferredHeight);
  int third=(w-Px(44))/3;
  for(int i=0;i<3;i++){
   int x=Px(14)+i*(third+Px(8));
   tools[2+i].SetBounds(x,y+Px(142),i==2?w-Px(14)-x:third,Px(32));
  }
  settings.SetBounds(0,head,w,Px(PanelHeight)+delta);
  details.SetBounds(Px(12),y+Px(188),w-Px(24),Px(110));
  consent.SetBounds(Px(12),y+Px(302),w-Px(24),Px(68));
  grip.SetBounds(w-Px(14),Height-Px(14),Px(14),Px(14));
  grip.Visible=height==Px(PanelHeight);
  grip.BringToFront();
  ResumeLayout(true);
  if(Visible)Location=Clamp(Location,Screen.FromControl(this).WorkingArea);
  Invalidate();
 }
 void LayoutSnapshot(Rectangle screen){
  int top=Px(Header)+Px(PanelHeight)+extraHeight;
  int available=Screen.FromControl(this).WorkingArea.Height-top-Px(MarginX);
  int height=Math.Min(Px(400),Math.Min(available,(Width-Px(2*MarginX))*screen.Height/screen.Width));
  if(height<1)throw new InvalidOperationException();
  int width=height*screen.Width/screen.Height;
  view.SetBounds((Width-width)/2,top,width,height);
  SizePanel(Px(PanelHeight)+height+Px(MarginX));
 }
 void UpdateTabStyle(){
  home.BackColor=settingsOpen?paper:soft;settingsTab.BackColor=settingsOpen?soft:paper;
  if(!contrast){home.ForeColor=settingsOpen?muted:accent;settingsTab.ForeColor=settingsOpen?accent:muted;}
 }
 void SelectTab(bool preferences){
  if(settingsOpen==preferences)return;
  if(preferences)Stop("Stopped. Your prompt is still here.");
  settingsOpen=preferences;
  foreach(Button b in tools)b.Visible=!preferences;
  prompt.Visible=task.Visible=status.Visible=stopKey.Visible=!preferences;
  settings.Visible=preferences;
  UpdateTabStyle();Invalidate();
  if(!preferences)prompt.Focus();
 }
 void MinimizeToOrb(){
  if(orb!=null)return;
  Stop("Ready. Microphone off.");
  SelectTab(false);
  orb=new BeaconOrb(orbColor,Px(60),RestoreFromOrb);
  orb.Location=new Point(Left+tools[1].Left,Top+tools[1].Top);
  orb.Show();
  Hide();
  orb.Activate();
 }
 void RestoreFromOrb(Point point){
  if(orb==null||IsDisposed)return;
  BeaconOrb previous=orb;orb=null;
  Location=Clamp(new Point(point.X-tools[1].Left,point.Y-tools[1].Top),Screen.FromPoint(point).WorkingArea);
  Show();previous.Dispose();Activate();prompt.Focus();
 }
}
