using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Linq;
using System.Text.RegularExpressions;
class Window:Form{
 Label status; TextBox dir; CheckBox wide,subs; Button go,restore;
 static string Find(){
  var def=Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)+@"\Steam";
  string steam=Convert.ToString(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",def))??def;
  var libs=new System.Collections.Generic.List<string>{steam,def};
  try{foreach(Match m in Regex.Matches(File.ReadAllText(Path.Combine(steam,@"steamapps\libraryfolders.vdf")),"\"path\"\\s*\"([^\"]+)\""))libs.Add(m.Groups[1].Value.Replace(@"\\",@"\"));}catch{}
  foreach(string lib in libs){string root=Path.Combine(lib.Replace('/','\\'),@"steamapps\common\BioShock Remastered");if(File.Exists(Path.Combine(root,@"Build\Final\BioshockHD.exe")))return root;}
  return "";
 }
 T Put<T>(T c,string s,int x,int y,int w,int h) where T:Control{
  c.Text=s;c.SetBounds(x,y,w,h);Controls.Add(c);return c;
 }
 Button Btn(string s,int x,int y,int w,bool primary){
  Button t=Put(new Button(),s,x,y,w,42);t.FlatStyle=FlatStyle.Flat;t.FlatAppearance.BorderSize=0;t.BackColor=primary?Color.FromArgb(239,197,122):Color.FromArgb(37,76,80);t.ForeColor=primary?Color.FromArgb(15,35,39):Color.White;t.Cursor=Cursors.Hand;return t;
 }
 Window(){
  Text="BioShock   /   Legacy Edition PL";Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(12,35,40);ForeColor=Color.WhiteSmoke;ClientSize=new Size(650,462);StartPosition=FormStartPosition.CenterScreen;
  FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;AutoScaleMode=AutoScaleMode.None;
  var accent=Color.FromArgb(239,197,122);
  Put(new Label(),"B I O S H O C K     /     L E G A C Y   E D I T I O N",28,25,585,22).ForeColor=accent;
  Put(new Label(),"Polskie napisy i interfejs",25,50,588,50).Font=new Font("Georgia",23);
  Put(new Label(),"Steam   •   27327739     /     Pozostaw język angielski w ustawieniach Steam.",29,105,601,30);
  Put(new Label(),"Folder gry",29,155,400,24).ForeColor=accent;
  dir=Put(new TextBox(),Find(),32,187,461,30);
  Btn("Wybierz…",506,178,112,false).Click+=(s,e)=>{using(var dlg=new FolderBrowserDialog()){dlg.Description="Wskaż folder BioShock Remastered";dlg.SelectedPath=dir.Text;dlg.ShowNewFolderButton=false;if(dlg.ShowDialog()==DialogResult.OK)dir.Text=dlg.SelectedPath;}};
  subs=Put(new CheckBox(),"Włącz napisy dialogowe i podpisy pod grafiką",31,238,588,29);
  wide=Put(new CheckBox(),"Ultrawide 3440 × 1440  •  zachowaj proporcje interfejsu  •  FOV 95°",31,273,605,30);
  subs.Checked=File.Exists(Patch.Profile);wide.Checked=subs.Checked&&Screen.PrimaryScreen.Bounds.Size==new Size(3440,1440);
  Put(new Label(),"Instalator tworzy kopię oryginałów w katalogu gry. Zamknij grę przed zmianą.",29,323,602,46).ForeColor=Color.FromArgb(175,206,205);
  status=Put(new Label(),"Polskie pliki są już w katalogu gry. Aby wrócić do wersji angielskiej, wybierz „Przywróć oryginały”.",30,245,575,68);go=Btn("Zainstaluj",360,387,258,true);restore=Btn("Przywróć oryginały",31,387,230,false);
  go.Click+=(s,e)=>Run(false);restore.Click+=(s,e)=>Run(true);dir.TextChanged+=(s,e)=>RefreshPath();RefreshPath();
 }
 void RefreshPath(){bool active=File.Exists(Path.Combine(dir.Text.Trim().Trim('"'),@"Kopia_BioShock_Legacy_PL\stan.txt"));restore.Enabled=active;go.Enabled=wide.AutoCheck=subs.AutoCheck=!active;wide.Visible=subs.Visible=!active; status.Visible=active;go.Text=active?"Zainstalowano":"Zainstaluj";}
 void Run(bool undo){
  try{UseWaitCursor=true;var p=new Patch(dir.Text);string msg=p.Run(undo,wide.Checked,subs.Checked);MessageBox.Show(this,msg,"BioShock PL",MessageBoxButtons.OK,MessageBoxIcon.Information);}
  catch(Exception e){MessageBox.Show(this,e.Message,"BioShock PL",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
  finally{UseWaitCursor=false;RefreshPath();}
 }
 [STAThread] static int Main(string[] args){
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  if(args.Length==2&&(args[0]=="/install"||args[0]=="/restore")){
   try{var p=new Patch(args[1]);Console.WriteLine(p.Run(args[0]=="/restore",true,true));return 0;}catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}
  }
  Application.Run(new Window());return 0;
 }
}

