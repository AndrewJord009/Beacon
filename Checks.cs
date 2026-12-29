using System;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
class Checks {
 static int count;
 static void Check(bool ok){if(!ok)throw new Exception("Failed test "+(count+1));count++;}
 [STAThread] static void Main(){
  foreach(string s in Voice.Phrases())Check(Voice.Command(s)!=null);
  Check(Voice.Command("BEACON, take a screenshot!")=="snapshot");
  Check(Voice.Command("Beacon, clear the prompt")=="clear");
  Check(Voice.Command("Beacon, ask")=="ask");
  Check(Voice.Command("Beacon, cancel")=="stop");
  foreach(string s in new[]{"stop","Beacon approve","Beacon, click","Beacon stop and type","Beacon dictate Beacon stop"})
   Check(Voice.Command(s)==null);
  Check(Voice.Transcript("Beacon, dictate Beacon, stop")=="Beacon, stop");
  Check(Beacon.SameRgb(new[]{0x112233},new[]{unchecked((int)0xff112233)}));
  Check(!Beacon.SameRgb(new[]{1},new[]{1,2}));
  using(var bitmap=new System.Drawing.Bitmap(63,55,System.Drawing.Imaging.PixelFormat.Format32bppRgb)){
   var region=new System.Drawing.Rectangle(5,3,49,49);
   var before=Beacon.ReadPixels(bitmap,region);
   bitmap.SetPixel(53,51,System.Drawing.Color.Red);
   var after=Beacon.ReadPixels(bitmap,region);
   Check(after.Length==2401 && (after[2400]&0xffffff)==0xff0000);
   Check(!Beacon.SameRgb(before,after));
  }
  Check(Voice.Append("", "Hello comma world period how are you question mark")=="Hello, world. How are you?");
  Check(Voice.Append("Done.", "next item")=="Done. Next item");
  Check(Voice.Append("Done.", "Beacon, dictate comma period")=="Done. comma period");
  Check(Voice.Append("", "the period of the wave")=="the period of the wave");
  Check(Voice.Append("", "an Oxford comma")=="an Oxford comma");
  Check(Voice.Command("Beacon, would you please undo that?")=="undo");
  Check(Voice.Command("Beacon, insert an exclamation point")=="!");
  var session=new Listening("First");
  Check(session.Accept("second phrase",1)=="dictated");
  Check(session.Accept("comma",1)=="dictated");
  Check(session.Accept("and third",1)=="dictated");
  Check(session.Accept("Beacon, insert question mark",1)=="dictated");
  Check(session.Text=="First second phrase, and third?");
  Check(session.Accept("Beacon, could you please clear the prompt?",.79f)=="uncertain");
  Check(session.Accept("Beacon, please take a screenshot",float.NaN)=="uncertain");
  Check(session.Accept("Beacon, clear my prompt",.8f)=="clear" && session.Text=="");
  Check(session.Accept("Beacon, scratch that",1)=="undo" && session.Text=="First second phrase, and third?");
  Check(session.Accept("Beacon, undo the last phrase",1)=="undo" && session.Text=="First second phrase, and third");
  Check(session.Accept("Beacon, dictate Beacon, stop",1)=="dictated" && session.Text.EndsWith("Beacon, stop"));
  Check(session.Accept("Beacon, done",0)=="finish");
  Check(session.Accept("Beacon, stop",0)=="stop");
  Check(session.Accept("Beacon, please take a screenshot",1)=="snapshot");
  Check(Voice.Append("Write","Beacon, dictate comma")=="Write comma");
  Check(!Listening.TimedOut(119999,29999));
  Check(Listening.TimedOut(120000,0) && Listening.TimedOut(30000,30000));
  var full=new Listening(new string('a',4096));
  Check(full.Accept("overflow",1)=="limit" && full.Text.Length==4096);
  var bounded=new Listening("");
  for(int i=0;i<51;i++)bounded.Accept("word",1);
  for(int i=0;i<50;i++)bounded.Accept("Beacon undo",1);
  Check(bounded.Accept("Beacon undo",1)=="empty" && bounded.Text=="word");
  Gate g=new Gate();
  Check(!g.Consume(true,true,true));
  g.Approve();g.Stop();Check(!g.Consume(true,true,true));
  for(int i=0;i<8;i++){
   g.Approve();Check(g.Consume((i&1)!=0,(i&2)!=0,(i&4)!=0)==(i==7));Check(!g.Armed);
  }
  foreach(string s in new[]{""," ","a\rb","a\nb","\t","\u007f",new string('a',81)})Check(!Gate.Literal(s));
  Check(Gate.Literal(new string('a',80)));
  var k=Native.Events("^%{A}");
  Check(k.Length==10 && k[0].scan=='^' && k[1].keyFlags==6);
  var m=Native.Events(null);
  Check(m.Length==2 && m[0].mouseFlags==2 && m[1].mouseFlags==4);
  Check(Marshal.SizeOf(typeof(Native.Input))==40);
  Check(new Mock().Describe("click").Contains("Mock"));
  using(var window=new Beacon()){
   Check(window.TopMost && window.Controls.Count>=9);
   window.Show();
   Application.DoEvents();
   var controls=window.Controls.Cast<Control>().ToList();
   var prompt=controls.OfType<TextBox>().Single();
   var status=controls.Single(c=>c.AccessibleRole==AccessibleRole.StatusBar);
   var buttons=controls.OfType<Button>();
   var stop=buttons.Single(b=>b.Text.StartsWith("Stop"));
   Check(stop.Visible && stop.Enabled && !prompt.ReadOnly);
   prompt.Text="Synthetic test only";
   buttons.Single(b=>b.Text=="Ask").PerformClick();
   Check(status.Text.Contains("Mock"));
   stop.PerformClick();
   Check(status.Text=="Stopped" && prompt.Text=="Synthetic test only");
   prompt.Text=new string('x',81);
   buttons.Single(b=>b.Text=="Type text").PerformClick();
   Check(status.Text.Contains("1-80") && !prompt.ReadOnly);
   Check(!controls.OfType<CheckBox>().Single().Visible);
   Check(window.FormBorderStyle==FormBorderStyle.None);
   buttons.Single(b=>b.Text=="Settings").PerformClick();
   Check(controls.OfType<OrbSettings>().Single().Visible && !prompt.Visible);
   buttons.Single(b=>b.Text=="Player").PerformClick();
   Check(prompt.Visible && prompt.Text.Length==81);
   buttons.Single(b=>b.Text=="Orb").PerformClick();
   Application.DoEvents();
   var orb=Application.OpenForms.OfType<BeaconOrb>().Single();
   Check(!window.Visible && orb.Visible && orb.TopMost && orb.Region!=null);
   orb.Close();
   Application.DoEvents();
   Check(window.Visible && orb.IsDisposed && prompt.Text.Length==81 && stop.Visible);
   window.Close();
  }
  Console.WriteLine(count+" checks passed");
 }
}

