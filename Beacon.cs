using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Speech.Recognition;
using System.Diagnostics;
using System.Text;

[assembly: System.Reflection.AssemblyTitle("Beacon")]
[assembly: System.Reflection.AssemblyProduct("Beacon")]
[assembly: System.Reflection.AssemblyDescription("Desktop prompt with local dictation, annotation and reviewed input")]
[assembly: System.Reflection.AssemblyVersion("0.1.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("0.1.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("0.1.0-preview.1")]

interface IPlanner { string Describe(string request); }
class Mock : IPlanner {
 public string Describe(string request) { return "Mock planner  /  No model connected. Choose a tool below."; }
}
class Gate {
 public bool Armed {get; private set;}
 public void Approve() { Armed=true; }
 public void Stop() { Armed=false; }
 public bool Consume(bool sameTarget, bool focused, bool clear) {
  bool ok=Armed && sameTarget && focused && clear;
  Stop();
  return ok;
 }
 public static bool Literal(string s) {
  return !String.IsNullOrWhiteSpace(s) && s.Length<=80 && Array.TrueForAll(s.ToCharArray(), c=>c>=32 && c<=126);
 }
}
static class Native {
 [StructLayout(LayoutKind.Sequential)]
 struct GuiInfo {
  public uint size,flags;
  public IntPtr active,focus,capture,menu,move,caret;
  public int left,top,right,bottom;
 }
 [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint thread,ref GuiInfo info);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,StringBuilder name,int capacity);
 [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int GetStyle(IntPtr h,int index);
 public static bool Editable(IntPtr h){
  var name=new StringBuilder(64);
  int style=GetStyle(h,-16);
  return GetClassName(h,name,name.Capacity)>0 && name.ToString()=="Edit" &&
   style!=0 && (style & (0x20|0x800|0x08000000))==0; // password, read-only, disabled
 }
 public static bool FocusedEdit(IntPtr window,IntPtr field){
  GuiInfo info=new GuiInfo();
  info.size=(uint)Marshal.SizeOf(typeof(GuiInfo));
  return GetGUIThreadInfo(0,ref info) && (info.flags & ~1u)==0 && info.active==window &&
   info.focus==field && info.capture==IntPtr.Zero && Editable(field);
 }
 [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(Point p);
 [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h,uint flag);
 [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h,StringBuilder b,int n);
 [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")] public static extern uint SendInput(uint count,Input[] input,int size);
 [StructLayout(LayoutKind.Explicit,Size=40)]
 public struct Input {
  [FieldOffset(0)] public uint type;
  [FieldOffset(10)] public ushort scan;
  [FieldOffset(12)] public uint keyFlags;
  [FieldOffset(20)] public uint mouseFlags;
 }
 public static Input[] Events(string s) {
  if(s==null) return new[]{new Input{mouseFlags=2},new Input{mouseFlags=4}};
  if(!Gate.Literal(s)) throw new ArgumentException();
  Input[] a=new Input[s.Length*2];
  for(int i=0;i<s.Length;i++){
   a[i*2]=new Input{type=1,scan=s[i],keyFlags=4};
   a[i*2+1]=new Input{type=1,scan=s[i],keyFlags=6};
  }
  return a;
 }
 [StructLayout(LayoutKind.Sequential)]
 struct Msg {
  public IntPtr window;
  public uint message;
  public UIntPtr wParam;
  public IntPtr lParam;
  public uint time;
  public Point location;
  public uint reserved;
 }
 [DllImport("user32.dll",EntryPoint="PeekMessageW")]
 static extern bool PeekMessage(out Msg msg,IntPtr window,uint first,uint last,uint flags);
 public static bool Clear(){
  Msg msg;
  // Leave queued hotkeys and mouse presses for the normal UI loop.
  if(PeekMessage(out msg,IntPtr.Zero,0x312,0x312,0) ||
     PeekMessage(out msg,IntPtr.Zero,0x201,0x201,0))return false;
  foreach(int k in new[]{1,2,4,5,6,16,17,18,27,91,92})
   if(GetAsyncKeyState(k)<0)return false;
  return true;
 }
}
class Beacon : Form {
 readonly TextBox prompt=new TextBox();
 readonly Label status=new Label(), task=new Label();
 readonly Button[] tools=new Button[5];
 readonly Timer timer=new Timer{Interval=50};
 readonly Gate gate=new Gate();
 readonly IPlanner planner=new Mock();
 SpeechRecognitionEngine speech;
 Bitmap frame,original;
 int[] patch;
 readonly CheckBox consent=new CheckBox();
 readonly Label details=new Label();
 PictureBox view;
 bool drawing, picking, hot;
 Point last,point;
 IntPtr child,root;
 uint process;
 string literal,title;
 Action approved;
 Stopwatch clock=new Stopwatch();
 const int PanelWidth=464, PanelHeight=188, MarginX=12;
 readonly float scale;
 static readonly bool contrast=SystemInformation.HighContrast;
 static readonly Color navy=contrast?SystemColors.WindowText:Color.FromArgb(23,35,55);
 static readonly Color teal=contrast?SystemColors.Highlight:Color.FromArgb(0,105,96);
 static readonly Color paper=contrast?SystemColors.Window:Color.White;
 static readonly Color soft=contrast?SystemColors.Control:Color.FromArgb(235,241,244);
 int Px(int value){return (int)Math.Round(value*scale);}
 void SizePanel(int height){
  ClientSize=new Size(Px(PanelWidth),height);
  if(!Visible)return;
  Rectangle area=Screen.FromControl(this).WorkingArea;
  Location=new Point(Math.Max(area.Left,Math.Min(Left,area.Right-Width)),
                     Math.Max(area.Top,Math.Min(Top,area.Bottom-Height)));
 }
 void LayoutSnapshot(Rectangle screen){
  int width=Px(PanelWidth-2*MarginX);
  int available=Screen.FromControl(this).WorkingArea.Height-(Height-ClientSize.Height)-Px(PanelHeight+MarginX);
  int height=Math.Min(Px(400),Math.Min(available,width*screen.Height/screen.Width));
  if(height<1)throw new InvalidOperationException();
  width=height*screen.Width/screen.Height;
  view.SetBounds((Px(PanelWidth)-width)/2,Px(PanelHeight),width,height);
  SizePanel(view.Bottom+Px(MarginX));
 }
 Button ButtonAt(string name,int x,int y,int w,Color color,Action action){
  Button b=new Button{Text=name,Bounds=new Rectangle(Px(x),Px(y),Px(w),Px(32)),
   FlatStyle=contrast?FlatStyle.System:FlatStyle.Flat,BackColor=color,
   ForeColor=color==soft?navy:Color.White,Cursor=Cursors.Hand};
  b.FlatAppearance.BorderSize=0;
  if(color==soft)b.FlatAppearance.MouseOverBackColor=Color.FromArgb(217,231,234);
  b.Click+=(s,e)=>action();
  Controls.Add(b);return b;
 }
 public Beacon(){
  SuspendLayout();
  Text="Beacon";TopMost=true;MaximizeBox=false;MinimizeBox=false;
  FormBorderStyle=FormBorderStyle.FixedSingle;AutoScaleMode=AutoScaleMode.None;
  Font=new Font("Segoe UI",9.5f);BackColor=paper;ForeColor=navy;
  using(Graphics g=CreateGraphics())scale=g.DpiX/96f;
  SizePanel(Px(PanelHeight));
  task.SetBounds(Px(12),Px(8),Px(340),Px(32));task.Font=new Font(Font,FontStyle.Bold);
  task.AutoEllipsis=true;task.UseMnemonic=false;task.TextAlign=ContentAlignment.MiddleLeft;
  Controls.Add(task);
  Button stop=ButtonAt("Stop   Esc",360,8,92,Color.FromArgb(172,39,54),()=>Stop("Stopped"));
  stop.TabIndex=7;stop.AccessibleName="Stop pending action (Escape)";
  prompt.Font=new Font("Segoe UI",11);prompt.BorderStyle=BorderStyle.FixedSingle;
  prompt.SetBounds(Px(12),Px(64)-prompt.PreferredHeight/2,Px(340),prompt.PreferredHeight);
  prompt.TabIndex=0;prompt.AccessibleName="Request or text to type";Controls.Add(prompt);
  tools[0]=ButtonAt("Ask",360,48,92,teal,Ask);
  prompt.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Ask();}};
  tools[1]=ButtonAt("Voice",12,88,98,soft,Listen);
  tools[2]=ButtonAt("View screen",116,88,122,soft,Snapshot);
  tools[3]=ButtonAt("Pick click",244,88,101,soft,Pick);
  tools[4]=ButtonAt("Type text",351,88,101,soft,TypeText);
  for(int i=0;i<tools.Length;i++)tools[i].TabIndex=i+1;
  status.SetBounds(Px(12),Px(130),Px(440),Px(56));status.UseMnemonic=false;
  status.Font=new Font("Segoe UI",9);status.ForeColor=contrast?navy:Color.FromArgb(64,82,100);
  status.AccessibleRole=AccessibleRole.StatusBar;Controls.Add(status);
  details.SetBounds(Px(12),Px(188),Px(440),Px(110));details.UseMnemonic=false;
  details.Font=new Font("Consolas",9.5f);details.Padding=new Padding(Px(8));
  details.BackColor=soft;details.Visible=false;Controls.Add(details);
  consent.SetBounds(Px(12),Px(302),Px(440),Px(68));consent.Visible=false;
  consent.TabIndex=6;
  consent.Text="I checked the target and action. It will not submit, purchase, delete, share sensitive data or make other consequential changes.";
  consent.CheckedChanged+=(s,e)=>{if(approved!=null)tools[0].Enabled=consent.Checked&&!gate.Armed;};
  Controls.Add(consent);
  view=new PictureBox{BackColor=navy,SizeMode=PictureBoxSizeMode.StretchImage,Visible=false,Cursor=Cursors.Cross};
  view.AccessibleName="Primary screen snapshot";
  Controls.Add(view);
  view.MouseDown+=(s,e)=>{
   if(e.Button!=MouseButtons.Left)return;
   if(picking){Review(Map(e.Location),null);return;}
   drawing=true;last=e.Location;
  };
  view.MouseUp+=(s,e)=>drawing=false;
  view.MouseMove+=(s,e)=>{
   if(!drawing||e.Button!=MouseButtons.Left||frame==null)return;
   Point next=e.Location;
   if(next==last)return;
   using(Graphics g=Graphics.FromImage(frame))
   using(Pen pen=new Pen(Color.OrangeRed,3)){
    g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
    pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Round;
    g.DrawLine(pen,last,next);
   }
   view.Invalidate(Rectangle.FromLTRB(Math.Min(last.X,next.X)-3,Math.Min(last.Y,next.Y)-3,
                                     Math.Max(last.X,next.X)+4,Math.Max(last.Y,next.Y)+4));
   last=next;
  };
  timer.Tick+=(s,e)=>Tick();
  KeyPreview=true;KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Stop("Stopped");};
  FormClosing+=(s,e)=>Stop("Closed");
  ActiveControl=prompt;ResumeLayout(true);
  Stop("Enter a request, choose Voice, or view the primary screen.\nStop clears the preview and cancels pending actions.");
 }
 Point Map(Point p){return new Point(p.X*original.Width/view.ClientSize.Width,p.Y*original.Height/view.ClientSize.Height);}
 void Ask(){
  if(!tools[0].Enabled || approved!=null)return;
  task.Text="Request   /   "+prompt.Text;
  status.Text=planner.Describe(prompt.Text);
 }
 void IdleButtons(bool enabled){
  foreach(Button b in tools)b.Enabled=enabled;
  prompt.ReadOnly=!enabled;
 }
 void DropFrame(){
  drawing=picking=false;view.Visible=false;view.Image=null;
  if(frame!=null)frame.Dispose();frame=null;SizePanel(Px(PanelHeight));
  if(original!=null)original.Dispose();original=null;
 }
 void Stop(string message){
  timer.Stop();gate.Stop();approved=null;literal=null;
  if(patch!=null)Array.Clear(patch,0,patch.Length);patch=null;
  consent.Visible=consent.Checked=details.Visible=false;details.Text="";title=null;
  if(hot)Native.UnregisterHotKey(Handle,1);hot=false;
  if(speech!=null){
   var old=speech;speech=null;
   try{old.RecognizeAsyncCancel();}catch(InvalidOperationException){}
   old.Dispose();
  }
  DropFrame();IdleButtons(true);tools[0].Text="Ask";tools[0].Click-=Confirm;
  task.Text="BEACON    /    Idle";status.Text=message;
 }
 bool Begin(string name){
  Stop("");
  hot=Native.RegisterHotKey(Handle,1,0,27);
  if(!hot){Stop("Global Escape unavailable. Operation cancelled.");return false;}
  IdleButtons(false);task.Text=name;clock.Restart();return true;
 }
 protected override void WndProc(ref Message m){
  if(m.Msg==0x312 && m.WParam.ToInt32()==1){Stop("Stopped by Escape");return;}
  base.WndProc(ref m);
 }
 void Listen(){
  if(!Begin("Listening   /   One phrase"))return;
  try{
   var engine=speech=new SpeechRecognitionEngine();
   engine.LoadGrammar(new DictationGrammar());
   if(engine.RecognizerInfo.Culture.TwoLetterISOLanguageName=="en"){
    var commands=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
    commands.Append(new Choices(Voice.Phrases()));
    engine.LoadGrammar(new Grammar(commands));
   }
   engine.SetInputToDefaultAudioDevice();
   engine.RecognizeCompleted+=(s,e)=>{
    if(IsDisposed||!IsHandleCreated)return;
    BeginInvoke((Action)(()=>{
     if(engine!=speech)return;
     if(e.Cancelled||e.Error!=null||e.Result==null){Stop("No phrase recognized.");return;}
     HandlePhrase(e.Result.Text,e.Result.Confidence);
    }));
   };
   status.Text="Listening for one phrase. Esc cancels.\nDictate text or say “Beacon, take a screenshot”.";
   engine.RecognizeAsync(RecognizeMode.Single);timer.Start();
  }catch(Exception){Stop("Local dictation unavailable. Check for an existing recognizer and microphone, or type.");}
 }
 void HandlePhrase(string phrase,float confidence){
  string command=Voice.Command(phrase);
  if(command=="stop"){Stop("Voice cancelled.");return;}
  if(command!=null && !(confidence>=0.80f)){
   Stop("Uncertain command. Prompt kept. Try again.");return;
  }
  Stop("Transcript ready. Review before use.");
  switch(command){
   case "snapshot": Snapshot();break;
   case "clear": prompt.Clear();status.Text="Prompt cleared.";break;
   case "ask": Ask();break;
   default: prompt.Text=Voice.Transcript(phrase);break;
  }
 }
 void Snapshot(){
  Stop("");
  try{
   Rectangle r=Screen.PrimaryScreen.Bounds;
   original=new Bitmap(r.Width,r.Height,System.Drawing.Imaging.PixelFormat.Format32bppRgb);
   using(Graphics g=Graphics.FromImage(original))g.CopyFromScreen(r.Location,Point.Empty,r.Size);
   LayoutSnapshot(r);
   // Keep only the clean reference at screen resolution. Draw on the small preview.
   frame=new Bitmap(original,view.ClientSize);
   view.Image=frame;view.Visible=true;task.Text="Snapshot   /   Local only";
   status.Text="Drag to draw on the snapshot. Pick click selects a point.\nView screen refreshes. Stop discards.";
  }catch(Exception){Stop("Screen capture failed.");}
 }
 void Pick(){
  if(frame==null)Snapshot();
  if(frame==null)return;
  picking=true;drawing=false;IdleButtons(false);
  task.Text="Select a point   /   No click yet";
  status.Text="Choose a point in the snapshot. Review follows.\nThe desktop may have changed since capture.";
 }
 void TypeText(){
  string value=prompt.Text;
  if(!Gate.Literal(value)){status.Text="Enter 1-80 printable ASCII characters. No shortcuts or line breaks.";return;}
  if(!Begin("Select destination"))return;
  literal=value;status.Text="Hover over a standard Windows Edit field within 4 seconds.\nIt must have focus at dispatch. Review follows.";timer.Start();
 }
 const int Radius=24;
 Rectangle RegionAt(Point p){return new Rectangle(p.X-Radius,p.Y-Radius,2*Radius+1,2*Radius+1);}
 // Read only the requested pixels. A subregion may retain its parent row stride.
 public static int[] ReadPixels(Bitmap bitmap,Rectangle region){
  var pixels=new int[checked(region.Width*region.Height)];
  var bits=bitmap.LockBits(region,System.Drawing.Imaging.ImageLockMode.ReadOnly,
                           System.Drawing.Imaging.PixelFormat.Format32bppRgb);
  try{
   if(bits.Stride==region.Width*4)Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);
   else for(int row=0;row<region.Height;row++)
    Marshal.Copy(IntPtr.Add(bits.Scan0,row*bits.Stride),pixels,row*region.Width,region.Width);
   return pixels;
  }finally{bitmap.UnlockBits(bits);}
 }
 public static bool SameRgb(int[] expected,int[] current){
  if(expected==null||current==null||expected.Length==0||expected.Length!=current.Length)return false;
  for(int i=0;i<expected.Length;i++)
   if(((expected[i]^current[i]) & 0xffffff)!=0)return false;
  return true;
 }
 bool Unchanged(){
  if(literal!=null)return Native.FocusedEdit(root,child);
  if(patch==null)return false;
  try{
   var area=RegionAt(point);
   using(var now=new Bitmap(area.Width,area.Height,System.Drawing.Imaging.PixelFormat.Format32bppRgb)){
    using(var g=Graphics.FromImage(now))g.CopyFromScreen(area.Location,Point.Empty,now.Size);
    var current=ReadPixels(now,new Rectangle(Point.Empty,now.Size));
    try{return SameRgb(patch,current);}
    finally{Array.Clear(current,0,current.Length);}
   }
  }catch(Exception){return false;}
 }
 void Review(Point p,string value){
  int[] selected=null;
  if(value==null){
   if(original==null || !new Rectangle(Point.Empty,original.Size).Contains(RegionAt(p))){
    Stop("Select a point farther from the screen edge.");return;
   }
   try{selected=ReadPixels(original,RegionAt(p));}
   catch(Exception){Stop("Could not verify the selected area. Take a fresh snapshot.");return;}
  }
  if(!Begin(value==null?"Review   /   Single left click":"Review   /   Literal typing")){
   if(selected!=null)Array.Clear(selected,0,selected.Length);return;
  }
  patch=selected;
  point=p;literal=value;child=Native.WindowFromPoint(p);root=Native.GetAncestor(child,2);
  Native.GetWindowThreadProcessId(root,out process);
  title=Caption();
  if(root==IntPtr.Zero||process==Process.GetCurrentProcess().Id||title.Length==0){
   Stop("Choose a titled window outside Beacon.");return;
  }
  if(value!=null && !Native.Editable(child)){Stop("Unsupported destination. Choose an enabled, writable standard Edit field.");return;}
  if(value==null && !Unchanged()){Stop("Screen changed. Take a fresh snapshot.");return;}
  SizePanel(Px(380));
  details.Text="Window: "+title.Substring(0,Math.Min(42,title.Length))+"  PID "+process+"\n"+
   (value==null?"One left click at "+p.X+", "+p.Y:"Type exactly: ["+value+"]");
  details.Visible=consent.Visible=true;consent.Enabled=true;
  status.Text="Review below. After approval, Alt+Tab to the target and hover over it.\nYou have 5 seconds. Escape cancels. No undo.";
  approved=()=>{
   if(!consent.Checked || gate.Armed)return;
   gate.Approve();consent.Enabled=false;tools[0].Enabled=false;clock.Restart();timer.Start();
  };
  tools[0].Text="Approve";tools[0].Click+=Confirm;
 }
 string Caption(){var b=new StringBuilder(512);Native.GetWindowText(root,b,b.Capacity);return b.ToString();}
 void Confirm(object sender,EventArgs args){if(approved!=null)approved();}
 void Tick(){
  long elapsed=clock.ElapsedMilliseconds;
  if(speech!=null){if(elapsed>=15000)Stop("Dictation timed out.");return;}
  if(!gate.Armed){
   if(elapsed>=4000)Review(Cursor.Position,literal);
   return;
  }
  status.Text="Focus target and hover over it. Escape cancels.\n"+Math.Max(0,5-elapsed/1000)+" seconds";
  if(elapsed<5000)return;
  timer.Stop();
  uint pid;Native.GetWindowThreadProcessId(root,out pid);
  Point cursor=Cursor.Position;
  bool same=pid==process && Caption()==title && Native.WindowFromPoint(point)==child &&
   Native.GetAncestor(child,2)==root && Native.GetAncestor(Native.WindowFromPoint(cursor),2)==root;
  if(!gate.Consume(same && consent.Checked,Native.GetForegroundWindow()==root,Native.Clear()&&elapsed<5500)){
   Stop("Cancelled. Target, focus, timing or keys changed.");return;
  }
  var events=Native.Events(literal);
  if(literal==null){
   if(!Unchanged()){Stop("Screen changed. Take a fresh snapshot.");return;}
   Cursor.Position=point;
   if(Cursor.Position!=point||Native.WindowFromPoint(point)!=child||Native.GetForegroundWindow()!=root||!Native.Clear()){
    Stop("Cancelled after pointer move.");return;
   }
  }
  if(!Unchanged() || Native.WindowFromPoint(point)!=child || Native.GetForegroundWindow()!=root ||
     !Native.Clear() || !consent.Checked || (literal==null && Cursor.Position!=point) || clock.ElapsedMilliseconds>=5500){
   Stop("Cancelled. Screen, field, focus, keys or timing changed.");return;
  }
  uint sent=Native.SendInput((uint)events.Length,events,Marshal.SizeOf(typeof(Native.Input)));
  Stop(sent==events.Length?"Input sent once. Verify the result in the target.":"Input blocked or incomplete. Check the target.");
 }
 [STAThread] static void Main(){Native.SetProcessDPIAware();Application.EnableVisualStyles();Application.Run(new Beacon());}
}



