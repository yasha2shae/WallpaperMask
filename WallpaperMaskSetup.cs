using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly:AssemblyTitle("WallpaperMask Setup")]
[assembly:AssemblyProduct("WallpaperMask")]
[assembly:AssemblyDescription("WallpaperMask installer and uninstaller")]
[assembly:AssemblyCompany("2shae")]
[assembly:AssemblyVersion("2.0.0.0")]
[assembly:AssemblyFileVersion("2.0.0.0")]

namespace WallpaperMaskInstaller {
    static class Installer {
        public const string Version="2.0.0";
        public const string SettingsKey=@"Software\WallpaperMask";
        const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
        const string UninstallKey=@"Software\Microsoft\Windows\CurrentVersion\Uninstall\WallpaperMask";
        public static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WallpaperMask-2shae");
        public static readonly string App=Path.Combine(Folder,"WallpaperMask.exe");
        public static readonly string IconFile=Path.Combine(Folder,"WallpaperMask.ico");
        public static readonly string Uninstaller=Path.Combine(Folder,"WallpaperMask-Uninstall.exe");
        static readonly string Desktop=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"WallpaperMask.lnk");
        static readonly string PublicDesktop=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),"WallpaperMask.lnk");
        static readonly string StartMenu=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"WallpaperMask.lnk");
        static readonly string OwnExe=Assembly.GetExecutingAssembly().Location;
        public static string T(string lang,string en,string ru){return lang=="ru"?ru:en;}
        public static string CurrentLanguage(){
            using(RegistryKey k=Registry.CurrentUser.OpenSubKey(SettingsKey))
                return k==null?"en":Convert.ToString(k.GetValue("Language","en"))=="ru"?"ru":"en";
        }
        public static bool Startup(){
            using(RegistryKey k=Registry.CurrentUser.OpenSubKey(RunKey))return k!=null&&k.GetValue("WallpaperMask")!=null;
        }
        public static bool DesktopExists(){return OwnShortcut(Desktop)||OwnShortcut(PublicDesktop);}
        static bool OwnShortcut(string file){
            if(!File.Exists(file))return false;
            try {
                Type shell=Type.GetTypeFromProgID("WScript.Shell");
                object o=Activator.CreateInstance(shell);
                object l=shell.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,o,new object[]{file});
                string target=Convert.ToString(l.GetType().InvokeMember("TargetPath",BindingFlags.GetProperty,null,l,null));
                Marshal.FinalReleaseComObject(l);Marshal.FinalReleaseComObject(o);
                return String.Equals(target,App,StringComparison.OrdinalIgnoreCase);
            }catch{return false;}
        }
        static void Shortcut(string file,string lang){
            if(File.Exists(file)&&!OwnShortcut(file))throw new IOException("Shortcut already belongs to another application: "+file);
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            Type shell=Type.GetTypeFromProgID("WScript.Shell");
            object o=Activator.CreateInstance(shell);
            object l=shell.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,o,new object[]{file});
            Type t=l.GetType();
            t.InvokeMember("TargetPath",BindingFlags.SetProperty,null,l,new object[]{App});
            t.InvokeMember("Arguments",BindingFlags.SetProperty,null,l,new object[]{""});
            t.InvokeMember("WorkingDirectory",BindingFlags.SetProperty,null,l,new object[]{Folder});
            t.InvokeMember("IconLocation",BindingFlags.SetProperty,null,l,new object[]{IconFile+",0"});
            t.InvokeMember("Description",BindingFlags.SetProperty,null,l,new object[]{T(lang,"WallpaperMask — desktop watermark mask","WallpaperMask — маска надписи на рабочем столе")});
            t.InvokeMember("Save",BindingFlags.InvokeMethod,null,l,null);
            Marshal.FinalReleaseComObject(l);Marshal.FinalReleaseComObject(o);
        }
        static void DeleteShortcut(string file){if(OwnShortcut(file))File.Delete(file);}
        static void RemovePublicShortcut(){try{DeleteShortcut(PublicDesktop);}catch(UnauthorizedAccessException){}catch(IOException){}}
        static bool StopApp(){
            bool stopped=false;
            foreach(Process p in Process.GetProcessesByName("WallpaperMask")){
                using(p){
                    string path;
                    try{path=p.MainModule.FileName;}catch{continue;}
                    if(!String.Equals(path,App,StringComparison.OrdinalIgnoreCase))continue;
                    try{
                        if(!p.HasExited){
                            p.Kill();
                            if(!p.WaitForExit(6000))throw new IOException("WallpaperMask did not stop.");
                            stopped=true;
                        }
                    }catch(InvalidOperationException){if(!p.HasExited)throw;}
                }
            }
            return stopped;
        }
        static byte[] ReadResource(string name){
            using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)){
                if(s==null)throw new IOException("Missing setup resource: "+name);
                using(MemoryStream m=new MemoryStream()){s.CopyTo(m);return m.ToArray();}
            }
        }
        static string Hash(byte[] b){using(SHA256 h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","").ToLowerInvariant();}
        static void VerifyPayload(byte[] app,byte[] ico){
            if(Hash(app)!="9d0a0f0e1cc138d0a2a2da22db6b9092543fee1e6e5f64cc81323f66e731dd9a"||
               Hash(ico)!="d03e5e9b5825f9ab36aef2801fb65818812bd2d6e649ca71d6646e3fff01981e")
                throw new IOException("Setup payload verification failed.");
        }
        // Prepare in the destination filesystem, keep previous files until all copies succeed.
        static void DeployFiles(string dest){
            byte[] app=ReadResource("WallpaperMask.exe"),ico=ReadResource("WallpaperMask.ico");
            VerifyPayload(app,ico);
            Directory.CreateDirectory(dest);
            string staging=Path.Combine(dest,".setup-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(staging);
            string[] files={"WallpaperMask.exe","WallpaperMask.ico","WallpaperMask-Uninstall.exe"};
            bool[] existed=new bool[files.Length],changed=new bool[files.Length];
            try{
                File.WriteAllBytes(Path.Combine(staging,files[0]),app);
                File.WriteAllBytes(Path.Combine(staging,files[1]),ico);
                File.Copy(OwnExe,Path.Combine(staging,files[2]));
                for(int i=0;i<files.Length;i++){
                    string final=Path.Combine(dest,files[i]),fresh=Path.Combine(staging,files[i]);
                    existed[i]=File.Exists(final);
                    if(existed[i])File.Replace(fresh,final,Path.Combine(staging,files[i]+".bak"));
                    else File.Move(fresh,final);
                    changed[i]=true;
                }
                if(Hash(File.ReadAllBytes(Path.Combine(dest,files[0])))!=Hash(app)||
                   Hash(File.ReadAllBytes(Path.Combine(dest,files[1])))!=Hash(ico))throw new IOException("Installed files did not verify.");
            }catch{
                for(int i=files.Length-1;i>=0;i--){
                    if(!changed[i])continue;
                    string final=Path.Combine(dest,files[i]),backup=Path.Combine(staging,files[i]+".bak");
                    if(existed[i]&&File.Exists(backup))File.Replace(backup,final,null);
                    else if(!existed[i]&&File.Exists(final))File.Delete(final);
                }
                throw;
            }finally{try{Directory.Delete(staging,true);}catch{}}
        }
        public static void Install(string lang,bool shortcut,bool startup){
            bool wasRunning=StopApp();
            try{DeployFiles(Folder);}catch{
                if(wasRunning&&File.Exists(App)){try{Launch();}catch{}}
                throw;
            }
            // Only our own language/autostart settings are modified; geometry is retained.
            using(RegistryKey k=Registry.CurrentUser.CreateSubKey(SettingsKey)){k.SetValue("Language",lang,RegistryValueKind.String);}
            using(RegistryKey k=Registry.CurrentUser.CreateSubKey(RunKey)){
                if(startup)k.SetValue("WallpaperMask","\""+App+"\"");
                else k.DeleteValue("WallpaperMask",false);
            }
            Shortcut(StartMenu,lang);
            if(shortcut){if(!OwnShortcut(PublicDesktop))Shortcut(Desktop,lang);}
            else{DeleteShortcut(Desktop);RemovePublicShortcut();}
            using(RegistryKey k=Registry.CurrentUser.CreateSubKey(UninstallKey)){
                k.SetValue("DisplayName","WallpaperMask");
                k.SetValue("DisplayVersion",Version);
                k.SetValue("Publisher","2shae");
                k.SetValue("InstallLocation",Folder);
                k.SetValue("DisplayIcon",IconFile+",0");
                k.SetValue("UninstallString","\""+Uninstaller+"\" --uninstall");
                k.SetValue("NoModify",1,RegistryValueKind.DWord);
                k.SetValue("NoRepair",1,RegistryValueKind.DWord);
                k.SetValue("EstimatedSize",(int)((new FileInfo(App).Length+new FileInfo(IconFile).Length+new FileInfo(Uninstaller).Length+1023)/1024),RegistryValueKind.DWord);
            }
        }
        public static void Launch(){
            Process.Start(new ProcessStartInfo(App,"--settings"){WorkingDirectory=Folder,UseShellExecute=false});
        }
        public static void Remove(string lang){
            StopApp();
            using(RegistryKey k=Registry.CurrentUser.OpenSubKey(RunKey,true)){if(k!=null)k.DeleteValue("WallpaperMask",false);}
            DeleteShortcut(StartMenu);DeleteShortcut(Desktop);RemovePublicShortcut();
            foreach(string path in new string[]{App,IconFile,Uninstaller})if(File.Exists(path))File.Delete(path);
            Registry.CurrentUser.DeleteSubKeyTree(UninstallKey,false);
            try{Directory.Delete(Folder,false);}catch{}
        }
        public static int Uninstall(bool copied){
            string lang=CurrentLanguage();
            if(!copied&&String.Equals(OwnExe,Uninstaller,StringComparison.OrdinalIgnoreCase)){
                string tmp=Path.Combine(Path.GetTempPath(),"WallpaperMask-Uninstall-"+Guid.NewGuid().ToString("N")+".exe");
                File.Copy(OwnExe,tmp);
                Process.Start(new ProcessStartInfo(tmp,"--uninstall-copy"){UseShellExecute=false});
                return 0;
            }
            if(MessageBox.Show(T(lang,"Remove WallpaperMask? Your mask geometry will be kept for future installations.","Удалить WallpaperMask? Размеры маски сохранятся для последующей установки."),
                "WallpaperMask",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return 0;
            try{
                Remove(lang);
                MessageBox.Show(T(lang,"WallpaperMask was removed. The original watermark is visible again.","WallpaperMask удалён. Исходная надпись снова отображается."),"WallpaperMask",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return 0;
            }catch(Exception ex){MessageBox.Show(ex.Message,"WallpaperMask",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}
        }
        public static void SelfTest(string output){
            string tmp=Path.Combine(Path.GetTempPath(),"WallpaperMask-Test-"+Guid.NewGuid().ToString("N"));
            try{
                DeployFiles(tmp);
                string a=Hash(File.ReadAllBytes(Path.Combine(tmp,"WallpaperMask.exe")));
                DeployFiles(tmp); // exercise upgrade replacement path too
                if(a!=Hash(File.ReadAllBytes(Path.Combine(tmp,"WallpaperMask.exe"))))throw new IOException("Upgrade hash mismatch.");
                if(Hash(File.ReadAllBytes(OwnExe))!=Hash(File.ReadAllBytes(Path.Combine(tmp,"WallpaperMask-Uninstall.exe"))))throw new IOException("Uninstaller copy mismatch.");
                string link=Path.Combine(tmp,"test.lnk");
                Shortcut(link,"ru");if(!OwnShortcut(link))throw new IOException("Shortcut verification failed.");
                DeleteShortcut(link);if(File.Exists(link))throw new IOException("Shortcut deletion failed.");
                File.WriteAllText(output,"PASS: embedded payload verification; fresh installation; upgrade; uninstaller copy; shortcut and deletion; SHA-256 "+a);
            }finally{if(Directory.Exists(tmp))Directory.Delete(tmp,true);}
        }
    }

    sealed class SetupWindow:Form {
        readonly double scale;
        readonly ComboBox language;
        readonly Label title,sub,languageLabel,section,folderLabel,note,done;
        readonly TextBox location;
        readonly CheckBox desktop,startup,launch;
        readonly Button install,cancel;
        readonly PictureBox logo;
        readonly bool upgrade;
        bool completed=false;
        static readonly Color Ink=Color.FromArgb(31,42,58),Muted=Color.FromArgb(88,104,125),Canvas=Color.FromArgb(247,249,252),Accent=Color.FromArgb(36,99,210);
        string Lang{get{return language.SelectedIndex==1?"ru":"en";}}
        string T(string en,string ru){return Installer.T(Lang,en,ru);}
        int S(int n){return (int)Math.Round(n*scale);}
        TControl Place<TControl>(Control parent,TControl c,int x,int y,int w,int h)where TControl:Control{
            c.SetBounds(S(x),S(y),S(w),S(h));parent.Controls.Add(c);return c;
        }
        Label LabelOf(Control parent,int x,int y,int w,int h){
            Label l=new Label();l.AutoSize=false;l.ForeColor=Ink;l.TextAlign=ContentAlignment.MiddleLeft;return Place(parent,l,x,y,w,h);
        }
        CheckBox Check(Control parent,int x,int y,int w,int h,bool check){
            CheckBox c=new CheckBox();c.AutoSize=false;c.Checked=check;return Place(parent,c,x,y,w,h);
        }
        public SetupWindow(Icon icon,string lang,bool test){
            scale=Math.Max(1,Program.Dpi()/96.0);
            SuspendLayout();AutoScaleMode=AutoScaleMode.None;
            Font=new Font("Segoe UI",10F,FontStyle.Regular,GraphicsUnit.Point);
            BackColor=Canvas;ForeColor=Ink;Icon=(Icon)icon.Clone();
            FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;
            StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(S(520),S(444));
            upgrade=File.Exists(Installer.App);
            logo=new PictureBox();logo.Image=icon.ToBitmap();logo.SizeMode=PictureBoxSizeMode.Zoom;Place(this,logo,22,19,48,48);
            title=LabelOf(this,84,13,412,35);title.Font=new Font("Segoe UI Semibold",17F,FontStyle.Bold);
            sub=LabelOf(this,84,50,412,46);sub.TextAlign=ContentAlignment.TopLeft;sub.ForeColor=Muted;
            Panel card=new Panel();card.BackColor=Color.White;Place(this,card,20,104,480,246);
            languageLabel=LabelOf(card,16,10,244,36);
            language=new ComboBox();language.DropDownStyle=ComboBoxStyle.DropDownList;language.Items.AddRange(new object[]{"English","Русский"});Place(card,language,286,16,174,28);
            section=LabelOf(card,16,54,442,28);section.Font=new Font("Segoe UI Semibold",11F,FontStyle.Bold);
            desktop=Check(card,16,87,442,30,upgrade?Installer.DesktopExists():true);
            startup=Check(card,16,120,442,30,Installer.Startup());
            launch=Check(card,16,153,442,30,true);
            folderLabel=LabelOf(card,16,188,442,23);
            location=new TextBox();location.ReadOnly=true;location.Text=Installer.Folder;location.BackColor=Canvas;Place(card,location,16,216,448,25);
            note=LabelOf(this,23,355,474,35);note.ForeColor=Muted;note.Font=new Font("Segoe UI",9F);
            done=LabelOf(this,23,104,474,236);done.Font=new Font("Segoe UI",13F);done.Visible=false;
            cancel=new Button();cancel.FlatStyle=FlatStyle.Flat;cancel.FlatAppearance.BorderColor=Color.FromArgb(204,213,226);cancel.BackColor=Color.White;cancel.ForeColor=Ink;
            install=new Button();install.FlatStyle=FlatStyle.Flat;install.FlatAppearance.BorderSize=0;install.BackColor=Accent;install.ForeColor=Color.White;
            Place(this,cancel,230,397,110,36);Place(this,install,350,397,150,36);
            cancel.Click+=delegate{Close();};install.Click+=delegate{
                if(completed){if(launch.Checked)try{Installer.Launch();}catch(Exception ex){MessageBox.Show(ex.Message,"WallpaperMask",MessageBoxButtons.OK,MessageBoxIcon.Warning);}Close();return;}
                install.Enabled=false;cancel.Enabled=false;
                try{
                    Installer.Install(Lang,desktop.Checked,startup.Checked);
                    completed=true;
                    card.Visible=false;note.Visible=false;done.Visible=true;
                    UpdateLanguage();cancel.Visible=false;
                }catch(Exception ex){
                    MessageBox.Show(T("Setup could not finish: ","Не удалось завершить установку: ")+ex.Message,"WallpaperMask",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    cancel.Enabled=true;
                }finally{install.Enabled=true;}
            };
            AcceptButton=install;CancelButton=cancel;
            language.SelectedIndex=lang=="ru"?1:0;language.SelectedIndexChanged+=delegate{UpdateLanguage();};
            UpdateLanguage();ResumeLayout(true);
        }
        void UpdateLanguage(){
            Text=T("WallpaperMask Setup","Установка WallpaperMask");
            title.Text="WallpaperMask";
            sub.Text=T("Version "+Installer.Version+" · "+(upgrade?"Update":"Install")+" for the current Windows user","Версия "+Installer.Version+" · "+(upgrade?"Обновление":"Установка")+" для текущего пользователя Windows");
            languageLabel.Text=T("Installer and app language","Язык установщика и приложения");
            section.Text=T("Installation options","Параметры установки");
            desktop.Text=T("Create a desktop shortcut","Создать ярлык на рабочем столе");
            startup.Text=T("Start with Windows","Запускать при входе в Windows");
            launch.Text=T("Open WallpaperMask after setup","Открыть WallpaperMask после установки");
            folderLabel.Text=T("Install location","Папка установки");
            note.Text=T("No administrator rights needed. Test Mode and your wallpaper are unchanged.","Права администратора не нужны. Test Mode и обои останутся без изменений.");
            cancel.Text=T("Cancel","Отмена");
            install.Text=completed?T("Finish","Готово"):(upgrade?T("Update","Обновить"):T("Install","Установить"));
            done.Text=T("WallpaperMask is ready.\n\n"+(launch.Checked?"Click Finish to open the application.":"Click Finish to close setup."),"WallpaperMask готов к работе.\n\n"+(launch.Checked?"Нажмите «Готово», чтобы открыть приложение.":"Нажмите «Готово», чтобы закрыть установщик."));
        }
        protected override void Dispose(bool disposing){if(disposing&&logo!=null&&logo.Image!=null){logo.Image.Dispose();logo.Image=null;}base.Dispose(disposing);}
        public void SelectLanguage(string value){language.SelectedIndex=value=="ru"?1:0;}
    }

    static class Program {
        [DllImport("shcore.dll")]static extern int SetProcessDpiAwareness(int value);
        [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")]static extern uint GetDpiForSystem();
        public static int Dpi(){try{return (int)GetDpiForSystem();}catch{return 96;}}
        [STAThread]static int Main(string[] args){
            try{SetProcessDpiAwareness(2);}catch{try{SetProcessDPIAware();}catch{}}
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            try{
                if(args.Length==1&&args[0]=="--uninstall")return Installer.Uninstall(false);
                if(args.Length==1&&args[0]=="--uninstall-copy")return Installer.Uninstall(true);
                if(args.Length==2&&args[0]=="--self-test"){Installer.SelfTest(args[1]);return 0;}
                using(Icon icon=Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location)){
                    if(args.Length==2&&args[0]=="--layout-check"){
                        Directory.CreateDirectory(args[1]);
                        using(SetupWindow f=new SetupWindow(icon,"en",true)){
                            f.ShowInTaskbar=false;f.Opacity=0;f.Show();Application.DoEvents();
                            foreach(string lang in new string[]{"en","ru"}){
                                f.SelectLanguage(lang);Application.DoEvents();f.PerformLayout();
                                using(Bitmap b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));b.Save(Path.Combine(args[1],"setup-"+lang+".png"));}
                            }
                            f.Close();
                        }
                        return 0;
                    }
                    using(SetupWindow f=new SetupWindow(icon,Installer.CurrentLanguage(),false)){Application.Run(f);}
                }
                return 0;
            }catch(Exception ex){MessageBox.Show(ex.Message,"WallpaperMask Setup",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}
        }
    }
}
