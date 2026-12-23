using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing;
using System.Security.Cryptography;
using Microsoft.Win32;
[assembly:AssemblyTitle("BioShock • Legacy Edition PL")]
[assembly:AssemblyDescription("Polskie napisy i profil panoramiczny 3440 × 1440")]
[assembly:AssemblyVersion("1.0.0.0")]

class Patch {
 public static string Profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),@"BioshockHD\Bioshock\Bioshock.ini");
 public string Root,Dir,Backup;
 public Dictionary<string,byte[]> Data=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
 Dictionary<string,string> orig=new Dictionary<string,string>();
 public static string Sum(byte[] b){if(b==null)return "-";using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(b)).Replace("-","");}
 public static byte[] Read(string f){return File.Exists(f)?File.ReadAllBytes(f):null;}
 public static string Hash(string f){return Sum(Read(f));}
 public static void Check(bool ok,string msg){if(!ok)throw new IOException(msg);}
 public Patch(string dir){
  Root=Path.GetFullPath(dir.Trim().Trim('"'));
  Dir=Path.Combine(Root,@"ContentBaked\pc"); Backup=Path.Combine(Root,"Kopia_BioShock_Legacy_PL");
  using(var zip=new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream("patch"),ZipArchiveMode.Read)){
   foreach(var e in zip.Entries){
    string n=e.FullName.Replace('/','\\');
    if(e.Name=="")continue;
    using(var z=e.Open())using(var buf=new MemoryStream()){
     z.CopyTo(buf);var bytes=buf.ToArray();
     if(n=="originals.txt"){foreach(string ln in Encoding.ASCII.GetString(bytes).Split('\n'))if(ln.Trim()!=""){var p=ln.Trim().Split('|');orig.Add(p[0],p[1]);}}
     else Data.Add(n,bytes);
    }
   }
  }
  Check(Data.Count>1&&Data.Count==orig.Count&&Data.Keys.All(k=>orig.ContainsKey(k)),"Uszkodzony pakiet.");
 }
 string Target(string k){return Path.Combine(Dir,k);}
 string Copy(string k){return Path.Combine(Backup,k);}
 public bool Installed {get{return File.Exists(Copy("stan.txt"));}}
 public static void Write(string f,byte[] b){
  if(b==null){File.Delete(f);return;}
  string tmp=f+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   File.WriteAllBytes(tmp,b);
   Check(Hash(tmp)==Sum(b),"Błąd zapisu "+f);
   if(File.Exists(f))File.Replace(tmp,f,null);else File.Move(tmp,f);
  }finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 static Encoding enc=Encoding.GetEncoding(28591);
 static string Get(string txt,string sec,string key,string val,out string changed){
  var rx=new Regex(@"(?im)^\["+Regex.Escape(sec)+@"\][ \t]*\r?\n(?:(?!\[)[^\n]*\n)*?"+Regex.Escape(key)+@"[ \t]*=[ \t]*(?<v>[^\r\n;]*)(?:;[^\n]*)?\r?$");
  var match=rx.Match(txt);Check(match.Success,"Brak opcji "+key+" w profilu. Uruchom grę i zamknij ją.");
  var q=match.Groups["v"];changed=val==null?txt:txt.Remove(q.Index,q.Length).Insert(q.Index,val);return q.Value;
 }
 public static byte[] Settings(byte[] ini,bool wide,bool captions,List<string> state){
  if(!wide&&!captions)return ini;
  Check(ini!=null,"Najpierw uruchom grę jeden raz i ją zamknij lub odznacz opcje profilu.");
  string text=enc.GetString(ini);
  var options=new List<string>();
  if(wide)options.AddRange(new[]{"WindowedViewportX=3440","WindowedViewportY=1440","FullscreenViewportX=3440","FullscreenViewportY=1440","StartupFullscreen=False","WindowDisplayMode=2","bMaintainUIScale=True","bHorizontalFOVLock=True","HorizontalFOV=95"});
  if(captions)options.AddRange(new[]{"DialogSubtitles=True","ArtSubtitles=True"});
  foreach(string pair in options){
   string[] p=pair.Split('=');string sec=Regex.IsMatch(p[0],"^(Window|Full|Startup)")?"WinDrv.WindowsClient":"ShockGame.ShockUserSettings";
   string old=Get(text,sec,p[0],p[1],out text);
   if(old!=p[1]){Check(Regex.IsMatch(old,@"^[A-Za-z0-9.+\- ]+$"),"Nietypowa wartość "+p[0]);state.Add(sec+"|"+p[0]+"|"+old+"|"+p[1]);}
  }
  return enc.GetBytes(text);
 }
 public static byte[] Restore(byte[] ini,string[] edits){
  if(ini==null)return null;
  string text=enc.GetString(ini);
  foreach(string line in edits){
   var p=line.Split('|');if(p.Length!=4)continue;
   string dummy;
   if(Get(text,p[0],p[1],null,out dummy)==p[3])Get(text,p[0],p[1],p[2],out text);
  }
  return enc.GetBytes(text);
 }
 void Validate(){
  Check(Process.GetProcessesByName("BioshockHD").Length==0,"Zamknij grę przed zmianą plików.");
  Check(File.Exists(Path.Combine(Root,@"Build\Final\BioshockHD.exe"))&&Directory.Exists(Path.Combine(Dir,"BinkMovies")),"Wskaż główny katalog gry z folderami Build i ContentBaked.");
  Check(File.ReadAllLines(Path.Combine(Root,@"Build\Final\Version.ini")).Any(x=>x.Trim()=="ChangeNumber=29852"),"Obsługiwana wersja to Legacy 29852 (Steam 27327739). Instalator nie zmieni tej wersji gry.");
 }
 public string Run(bool undo,bool wide,bool captions){
  Validate();
  var before=new Dictionary<string,byte[]>();var next=new Dictionary<string,byte[]>();
  var edits=new List<string>();
  Check(undo?Installed:!Directory.Exists(Backup),undo?"Nie znaleziono kopii do przywrócenia.":"Kopia już istnieje. Użyj opcji przywracania. Jeśli operacja została przerwana, sprawdź folder kopii.");
  var ini=Read(Profile);byte[] cfg=ini;
  foreach(var pair in Data){
   var key=pair.Key;var f=Target(key);byte[] old=Read(f);
   if(!undo){
    Check(Sum(old)==orig[key],"Inna wersja lub modyfikacja pliku "+key+". Nie nadpisano plików.");
    next[f]=pair.Value;
   }else{
    Check(Sum(old)==Sum(pair.Value)||Sum(old)==orig[key],"Plik "+key+" zmieniono po instalacji. Nie nadpisano zmian. Kopia jest w "+Backup);
    var save=Read(Copy(key));Check(Sum(save)==orig[key],"Brak lub uszkodzenie kopii "+key);
    next[f]=save;
   }
   before[f]=old;
  }
  if(!undo)cfg=Settings(ini,wide,captions,edits);
  else if(File.Exists(Copy("profil.txt"))){
   string[] lines=File.ReadAllLines(Copy("profil.txt"));
   Check(lines.Length>0&&lines[0]==Profile,"Przywróć ustawienia z tego samego konta Windows.");
   cfg=Restore(ini,lines.Skip(1).ToArray());
  }
  if(Sum(cfg)!=Sum(ini)){before[Profile]=ini;next[Profile]=cfg;}
  if(!undo){
   Directory.CreateDirectory(Backup);Directory.CreateDirectory(Copy("BinkMovies"));Directory.CreateDirectory(Copy("FlashMovies"));
   foreach(var k in Data.Keys)if(before[Target(k)]!=null)Write(Copy(k),before[Target(k)]);
   if(edits.Count!=0){Write(Copy("Bioshock.ini"),ini);File.WriteAllLines(Copy("profil.txt"),new[]{Profile}.Concat(edits));}
   File.WriteAllText(Copy("stan.txt"),"BioShock Legacy PL 1.0 | 29852");
  }
  var done=new List<string>();
  try{
   foreach(var kv in next){
    Check(Hash(kv.Key)==Sum(before[kv.Key]),"Plik został zmieniony w trakcie operacji: "+kv.Key);
    if(Sum(before[kv.Key])==Sum(kv.Value))continue;
    Write(kv.Key,kv.Value);done.Add(kv.Key);Check(Hash(kv.Key)==Sum(kv.Value),"Błąd weryfikacji "+kv.Key);
   }
  }catch{
   foreach(var f in done.AsEnumerable().Reverse())Write(f,before[f]);throw;
  }
  if(undo){
   string archived=Backup+"_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");Directory.Move(Backup,archived);
   return "Przywrócono oryginały. Kopia pozostała w katalogu "+Path.GetFileName(archived)+".";
  }
  return "Spolszczenie gotowe. Uruchom grę przez Steam w języku angielskim.\n\nKopia oryginałów: "+Backup+"\nZmienione ustawienia profilu: "+edits.Count+".";
 }
}


