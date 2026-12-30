using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using WallpaperMaskCommon;

[assembly: System.Reflection.AssemblyTitle("WallpaperMask")]
[assembly: System.Reflection.AssemblyProduct("WallpaperMask")]
[assembly: System.Reflection.AssemblyCompany("2shae")]
[assembly: System.Reflection.AssemblyVersion("2.1.1.0")]
[assembly: System.Reflection.AssemblyFileVersion("2.1.1.0")]

namespace WallpaperMask {
    // Desktop-only cosmetic overlay. No driver, boot, system-file, or Explorer-memory changes.
    static class Native {
        internal const int GWL_EXSTYLE = -20;
        internal const uint WS_EX_TOPMOST = 8;
        internal const uint GW_HWNDPREV = 3;
        internal const uint SWP_NOSIZE = 1, SWP_NOMOVE = 2, SWP_NOACTIVATE = 0x10, SWP_NOOWNERZORDER = 0x200;
        internal const int SW_SHOWNOACTIVATE = 4;
        internal static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        internal delegate bool EnumProc(IntPtr hwnd, IntPtr lparam);
        [DllImport("user32.dll")] internal static extern bool EnumWindows(EnumProc proc, IntPtr lp);
        [DllImport("user32.dll", CharSet=CharSet.Unicode)] internal static extern IntPtr FindWindowEx(IntPtr parent, IntPtr child, string cls, string title);
        [DllImport("user32.dll")] internal static extern IntPtr GetWindow(IntPtr hwnd, uint cmd);
        [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern bool ShowWindow(IntPtr hwnd, int cmd);
        [DllImport("user32.dll", EntryPoint="GetWindowLongW")] internal static extern int GetWindowLong(IntPtr hwnd, int n);
        [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")] internal static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint key, byte alpha, uint flags);
        [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
        [DllImport("shcore.dll")] internal static extern int SetProcessDpiAwareness(int value);
        [DllImport("user32.dll")] internal static extern uint GetDpiForSystem();
        internal static void EnableDpi() { try { SetProcessDpiAwareness(2); } catch { try { SetProcessDPIAware(); } catch {} } }
        internal static int Dpi() { try { return (int)GetDpiForSystem(); } catch { return 96; } }
        internal static IntPtr DesktopHost() {
            IntPtr result=IntPtr.Zero;
            EnumWindows(delegate(IntPtr h, IntPtr l) {
                if (FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null)!=IntPtr.Zero && IsWindowVisible(h)) { result=h; return false; }
                return true;
            }, IntPtr.Zero);
            return result;
        }
    }
    // Current source on the primary display; IDesktopWallpaper respects slide shows.
    [ComImport, Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDesktopWallpaper {
        void SetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitor, [MarshalAs(UnmanagedType.LPWStr)] string path);
        [return:MarshalAs(UnmanagedType.LPWStr)] string GetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitor);
        [return:MarshalAs(UnmanagedType.LPWStr)] string GetMonitorDevicePathAt(uint index);
        uint GetMonitorDevicePathCount();
        void GetMonitorRECT([MarshalAs(UnmanagedType.LPWStr)] string monitor, out RECT rect);
        void SetBackgroundColor(uint color);
        uint GetBackgroundColor();
        void SetPosition(int position);
        int GetPosition();
    }
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left,Top,Right,Bottom; }
    sealed class Wallpaper {
        public string Path;
        public int Style;
        public Color Background;
        public Rectangle Extent;
        public string Signature;
        public static Wallpaper Read(Rectangle screen) {
            Wallpaper w = new Wallpaper();
            w.Extent=screen;
            w.Background=SystemColors.Desktop;
            w.Style=10;
            string path=null;
            using (RegistryKey k=Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop")) {
                if (k!=null) {
                    path=Convert.ToString(k.GetValue("Wallpaper",""));
                    int st;
                    if (Int32.TryParse(Convert.ToString(k.GetValue("WallpaperStyle","10")),out st)) w.Style=st;
                    if (Convert.ToString(k.GetValue("TileWallpaper","0"))=="1") w.Style=1;
                }
            }
            object o=null;
            try {
                Type t=Type.GetTypeFromCLSID(new Guid("C2CF3110-460E-4FC1-B9D0-8A1C0C9CC4BD"));
                o=Activator.CreateInstance(t);
                IDesktopWallpaper dw=(IDesktopWallpaper)o;
                uint col=dw.GetBackgroundColor();
                w.Background=Color.FromArgb((int)(col&255),(int)((col>>8)&255),(int)((col>>16)&255));
                uint count=dw.GetMonitorDevicePathCount();
                for(uint i=0;i<count;i++) {
                    string id=dw.GetMonitorDevicePathAt(i);
                    RECT r; dw.GetMonitorRECT(id,out r);
                    if (r.Left==screen.Left && r.Top==screen.Top && r.Right==screen.Right && r.Bottom==screen.Bottom) {
                        string current=dw.GetWallpaper(id);
                        if (!String.IsNullOrEmpty(current) && File.Exists(current)) path=current;
                        switch(dw.GetPosition()) {
                            case 0:w.Style=0;break; case 1:w.Style=1;break; case 2:w.Style=2;break;
                            case 3:w.Style=6;break; case 4:w.Style=10;break; case 5:w.Style=22;break;
                        }
                        break;
                    }
                }
            } catch {} finally { if(o!=null) try {Marshal.FinalReleaseComObject(o);} catch {} }
            // The transcoded cache is refreshed by Windows when the user changes wallpaper (including Spotlight).
            string transcoded=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                 @"Microsoft\Windows\Themes\TranscodedWallpaper");
            DateTime cacheDate=DateTime.MinValue;
            if(File.Exists(transcoded)) cacheDate=File.GetLastWriteTimeUtc(transcoded);
            if(String.IsNullOrEmpty(path) || !File.Exists(path)) {
                if(File.Exists(transcoded)) path=transcoded; else path=null;
            }
            w.Path=path;
            if(w.Style==22) w.Extent=SystemInformation.VirtualScreen;
            long stamp=path!=null?File.GetLastWriteTimeUtc(path).Ticks:0;
            w.Signature=(path??"")+"|"+stamp+"|"+cacheDate.Ticks+"|"+w.Style+"|"+w.Extent.ToString()+"|"+w.Background.ToArgb();
            return w;
        }
        public Bitmap Draw(Rectangle mask) {
            Bitmap result=new Bitmap(mask.Width,mask.Height);
            using(Graphics g=Graphics.FromImage(result)) {
                g.Clear(Background);
                if(Path==null) return result;
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                g.TranslateTransform(-mask.Left,-mask.Top);
                try {
                    using(FileStream fs=new FileStream(Path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
                    using(Image image=Image.FromStream(fs)) {
                        Rectangle dst=Extent;
                        if(Style==1) {
                            using(TextureBrush brush=new TextureBrush(image,WrapMode.Tile)) {
                                brush.TranslateTransform(Extent.Left,Extent.Top);
                                g.FillRectangle(brush,Extent);
                            }
                        } else {
                            if(Style==0) dst=new Rectangle(Extent.Left+(Extent.Width-image.Width)/2,Extent.Top+(Extent.Height-image.Height)/2,image.Width,image.Height);
                            else if(Style==6 || Style==10 || Style==22) {
                                double sx=(double)Extent.Width/image.Width, sy=(double)Extent.Height/image.Height;
                                double s=Style==6?Math.Min(sx,sy):Math.Max(sx,sy);
                                int ww=(int)Math.Round(image.Width*s), hh=(int)Math.Round(image.Height*s);
                                dst=new Rectangle(Extent.Left+(Extent.Width-ww)/2,Extent.Top+(Extent.Height-hh)/2,ww,hh);
                            }
                            if(dst.Width==image.Width && dst.Height==image.Height) g.DrawImageUnscaled(image,dst.Location);
                            else g.DrawImage(image,dst,0,0,image.Width,image.Height,GraphicsUnit.Pixel);
                        }
                    }
                } catch { result.Dispose(); throw; }
            }
            return result;
        }
    }
    sealed class MaskWindow : Form {
        Bitmap image;
        protected override CreateParams CreateParams {
            get { CreateParams p=base.CreateParams; p.ExStyle|=0x80|0x20|0x08000000|0x80000; return p; }
        }
        protected override bool ShowWithoutActivation { get {return true;} }
        public MaskWindow() { FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false; StartPosition=FormStartPosition.Manual; DoubleBuffered=true; }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Native.SetLayeredWindowAttributes(Handle,0,255,2); }
        public void SetImage(Bitmap next) { Bitmap old=image; image=next; if(old!=null) old.Dispose(); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e) { if(image!=null) e.Graphics.DrawImageUnscaled(image,0,0); }
        protected override void WndProc(ref Message m) {
            if(m.Msg==0x84) {m.Result=new IntPtr(-1);return;} // HTTRANSPARENT
            if(m.Msg==0x21) {m.Result=new IntPtr(3);return;}  // MA_NOACTIVATE
            base.WndProc(ref m);
        }
        protected override void Dispose(bool disposing) {if(disposing&&image!=null){image.Dispose();image=null;}base.Dispose(disposing);}
    }
    sealed class SettingsDialog : Form {
        readonly Label heading, subtitle, geometryTitle, languageLabel, widthLabel, heightLabel, rightLabel, bottomLabel, units;
        readonly ComboBox languages;
        readonly NumericUpDown width, height, right, bottom;
        readonly CheckBox showMask, startup;
        readonly Button apply, cancel;
        readonly PictureBox logo;
        readonly double scale;
        readonly ModernLayout layout=new ModernLayout();
        public string Language {get{return Localization.At(languages.SelectedIndex);}}
        public int MaskWidth {get{return (int)width.Value;}}
        public int MaskHeight {get{return (int)height.Value;}}
        public int RightOffset {get{return (int)right.Value;}}
        public int BottomOffset {get{return (int)bottom.Value;}}
        public bool MaskEnabled {get{return showMask.Checked;}}
        public bool StartWithWindows {get{return startup.Checked;}}
        string T(string en,string ru){return Localization.T(Language,en,ru);}
        static readonly Color Ink=Color.FromArgb(26,26,26);
        static readonly Color Secondary=Color.FromArgb(88,88,88);
        static readonly Color Canvas=Color.FromArgb(243,243,243);
        static readonly Color Accent=Color.FromArgb(0,95,184);
        int S(int x){return (int)Math.Round(x*scale);}
        TControl Place<TControl>(Control parent,TControl control,int x,int y,int w,int h) where TControl:Control {
            control.SetBounds(S(x),S(y),S(w),S(h));
            parent.Controls.Add(control);
            return control;
        }
        Label LabelOf(Control parent,int x,int y,int w,int h) {
            Label l=new Label();l.AutoSize=false;l.TextAlign=ContentAlignment.MiddleLeft;l.ForeColor=Ink;
            return Place(parent,l,x,y,w,h);
        }
        Panel Card(int y,int h) {
            Panel p=new Panel();p.BackColor=Color.White;return Place(this,p,20,y,520,h);
        }
        public SettingsDialog(Icon appIcon,string language,int w,int h,int x,int y,bool enabled,bool start) {
            scale=Math.Max(1,Native.Dpi()/96.0);
            SuspendLayout();
            AutoScaleMode=AutoScaleMode.None;
            Font=Localization.UiFont(10F,FontStyle.Regular,false);
            ForeColor=Ink;BackColor=Canvas;Icon=(Icon)appIcon.Clone();
            FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;StartPosition=FormStartPosition.CenterScreen;
            AutoSize=false;ClientSize=new Size(S(560),S(534));ShowInTaskbar=true;

            logo=new PictureBox();logo.SizeMode=PictureBoxSizeMode.Zoom;logo.Image=appIcon.ToBitmap();
            Place(this,logo,22,20,48,48);
            heading=LabelOf(this,84,15,454,32);heading.Font=Localization.UiFont(18F,FontStyle.Bold,true);
            subtitle=LabelOf(this,84,49,454,46);subtitle.TextAlign=ContentAlignment.TopLeft;subtitle.ForeColor=Secondary;
            Panel preferences=Card(102,112);
            languageLabel=LabelOf(preferences,16,9,264,36);
            languages=new ComboBox();languages.DropDownStyle=ComboBoxStyle.DropDownList;languages.Items.AddRange(Localization.Names);
            Place(preferences,languages,300,14,204,30);
            showMask=new CheckBox();showMask.AutoSize=false;showMask.Checked=enabled;
            Place(preferences,showMask,16,45,488,28);
            startup=new CheckBox();startup.AutoSize=false;startup.Checked=start;
            Place(preferences,startup,16,77,488,28);

            Panel geometry=Card(224,188);
            geometryTitle=LabelOf(geometry,16,7,488,29);geometryTitle.Font=Localization.UiFont(11F,FontStyle.Bold,true);
            widthLabel=LabelOf(geometry,16,39,328,32);width=NumberOf(geometry,w,100,700,42);
            heightLabel=LabelOf(geometry,16,75,328,32);height=NumberOf(geometry,h,30,250,78);
            rightLabel=LabelOf(geometry,16,111,328,32);right=NumberOf(geometry,x,0,200,114);
            bottomLabel=LabelOf(geometry,16,147,328,32);bottom=NumberOf(geometry,y,0,200,150);
            units=LabelOf(this,23,416,514,52);units.ForeColor=Secondary;units.Font=Localization.UiFont(9F,FontStyle.Regular,false);

            apply=new Button();apply.FlatStyle=FlatStyle.Flat;apply.FlatAppearance.BorderSize=0;apply.BackColor=Accent;apply.ForeColor=Color.White;apply.DialogResult=DialogResult.OK;
            cancel=new Button();cancel.FlatStyle=FlatStyle.Flat;cancel.FlatAppearance.BorderColor=Color.FromArgb(205,205,205);cancel.BackColor=Color.White;cancel.ForeColor=Ink;cancel.DialogResult=DialogResult.Cancel;
            Place(this,cancel,250,482,140,38);Place(this,apply,402,482,138,38);
            AcceptButton=apply;CancelButton=cancel;
            layout.Capture(this);
            languages.SelectedIndex=Localization.Index(language);
            languages.SelectedIndexChanged+=delegate {UpdateLanguage();};
            UpdateLanguage();
            ResumeLayout(true);
        }
        NumericUpDown NumberOf(Control parent,int v,int min,int max,int y) {
            NumericUpDown n=new NumericUpDown();n.Minimum=min;n.Maximum=max;n.Value=Math.Max(min,Math.Min(max,v));n.Increment=5;n.TextAlign=HorizontalAlignment.Right;n.ThousandsSeparator=false;
            return Place(parent,n,376,y,128,30);
        }
        void UpdateLanguage() {
            Text=T("WallpaperMask settings","Настройки WallpaperMask");
            heading.Text="WallpaperMask";subtitle.Text=T("Hide the desktop watermark while keeping your wallpaper.","Скрывает надпись на рабочем столе, сохраняя обои.");
            languageLabel.Text=T("Language","Язык");
            showMask.Text=T("Show mask","Показывать маску");
            startup.Text=T("Start with Windows","Запускать при входе в Windows");
            geometryTitle.Text=T("Mask area","Область маски");
            widthLabel.Text=T("Width","Ширина");
            heightLabel.Text=T("Height","Высота");
            rightLabel.Text=T("Right offset","Отступ справа");
            bottomLabel.Text=T("Bottom offset","Отступ снизу");
            units.Text=T("Dimensions are logical pixels (100% display scale).","Размеры указаны в логических пикселях (масштаб 100%).");
            apply.Text=T("Apply","Применить");cancel.Text=T("Cancel","Отмена");
            layout.Apply(this,Language);
        }
        internal void VerifyLayout(){layout.Verify(this,Language);}
        internal void SelectLanguage(string language){languages.SelectedIndex=Localization.Index(language);}
        protected override void Dispose(bool disposing) {if(disposing&&logo!=null&&logo.Image!=null){logo.Image.Dispose();logo.Image=null;}base.Dispose(disposing);}
    }
    sealed class MaskContext : ApplicationContext {
        readonly MaskWindow window=new MaskWindow();
        readonly NotifyIcon tray=new NotifyIcon();
        readonly Timer timer=new Timer();
        readonly ToolStripMenuItem enabledItem, startupItem, settingsItem, refreshItem, exitItem;
        readonly Icon appIcon;
        const string SettingsKey=@"Software\WallpaperMask";
        const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
        int width=320,height=94,offsetX=0,offsetY=0;
        bool enabled=true,force=true;
        string language=Localization.Read(),signature="";
        DateTime nextRefresh=DateTime.MinValue;
        public MaskContext(Icon icon,bool openSettings) {
            appIcon=icon;
            using(RegistryKey k=Registry.CurrentUser.OpenSubKey(SettingsKey)) {
                if(k!=null) {
                    width=ReadSetting(k,"Width",320,100,700);height=ReadSetting(k,"Height",94,30,250);
                    offsetX=ReadSetting(k,"OffsetX",0,0,200);offsetY=ReadSetting(k,"OffsetY",0,0,200);
                    language=Localization.ReadLanguage(k,Localization.SystemLanguage());
                    enabled=ReadSetting(k,"Enabled",1,0,1)==1;
                }
            }
            tray.Icon=appIcon;
            ContextMenuStrip menu=new ContextMenuStrip();
            enabledItem=new ToolStripMenuItem("",null,delegate {enabled=!enabled;SaveSettings();UpdateMenu();force=true;if(!enabled)window.Hide();else Tick(null,EventArgs.Empty);});
            settingsItem=new ToolStripMenuItem("",null,delegate {Adjust();});
            refreshItem=new ToolStripMenuItem("",null,delegate {force=true;Tick(null,EventArgs.Empty);});
            startupItem=new ToolStripMenuItem("",null,delegate {SetStartup(!StartupEnabled());UpdateMenu();});
            exitItem=new ToolStripMenuItem("",null,delegate {ExitThread();});
            menu.Items.Add(enabledItem);menu.Items.Add(settingsItem);menu.Items.Add(refreshItem);menu.Items.Add(startupItem);
            menu.Items.Add(new ToolStripSeparator());menu.Items.Add(exitItem);
            tray.ContextMenuStrip=menu;UpdateMenu();tray.Visible=true;tray.DoubleClick+=delegate {Adjust();};
            timer.Interval=800;timer.Tick+=Tick;timer.Start();Tick(null,EventArgs.Empty);
            if(openSettings){Timer once=new Timer();once.Interval=300;once.Tick+=delegate {once.Stop();once.Dispose();Adjust();};once.Start();}
        }
        string T(string en,string ru){return Localization.T(language,en,ru);}
        void UpdateMenu() {
            tray.Text="WallpaperMask";
            tray.ContextMenuStrip.RightToLeft=Localization.IsRtl(language)?RightToLeft.Yes:RightToLeft.No;
            enabledItem.Text=T("Show mask","Показывать маску");enabledItem.Checked=enabled;
            settingsItem.Text=T("Settings…","Настройки…");
            refreshItem.Text=T("Refresh wallpaper","Обновить обои");
            startupItem.Text=T("Start with Windows","Запускать при входе в Windows");startupItem.Checked=StartupEnabled();
            exitItem.Text=T("Exit (show watermark)","Выход (показать надпись)");
        }
        static int ReadSetting(RegistryKey k,string name,int fallback,int min,int max) {
            int n;return Int32.TryParse(Convert.ToString(k.GetValue(name,fallback)),out n)?Math.Max(min,Math.Min(max,n)):fallback;
        }
        bool StartupEnabled(){using(RegistryKey k=Registry.CurrentUser.OpenSubKey(RunKey))return k!=null&&k.GetValue("WallpaperMask")!=null;}
        void SetStartup(bool value) {
            try {
                using(RegistryKey k=Registry.CurrentUser.CreateSubKey(RunKey)) {
                    if(!value)k.DeleteValue("WallpaperMask",false);
                    else k.SetValue("WallpaperMask","\""+Application.ExecutablePath+"\"");
                }
            }catch(Exception ex){MessageBox.Show(ex.Message,"WallpaperMask",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }
        void SaveSettings(){using(RegistryKey k=Registry.CurrentUser.CreateSubKey(SettingsKey)){
            k.SetValue("Width",width,RegistryValueKind.DWord);k.SetValue("Height",height,RegistryValueKind.DWord);
            k.SetValue("OffsetX",offsetX,RegistryValueKind.DWord);k.SetValue("OffsetY",offsetY,RegistryValueKind.DWord);
            Localization.WriteLanguage(k,language);
            k.SetValue("Enabled",enabled?1:0,RegistryValueKind.DWord);
        }}
        void Adjust() {
            using(SettingsDialog f=new SettingsDialog(appIcon,language,width,height,offsetX,offsetY,enabled,StartupEnabled())) {
                if(f.ShowDialog()==DialogResult.OK) {
                    width=f.MaskWidth;height=f.MaskHeight;offsetX=f.RightOffset;offsetY=f.BottomOffset;language=f.Language;enabled=f.MaskEnabled;
                    if(f.StartWithWindows!=StartupEnabled())SetStartup(f.StartWithWindows);
                    SaveSettings();UpdateMenu();force=true;
                    if(!enabled)window.Hide();else Tick(null,EventArgs.Empty);
                }
            }
        }
        Rectangle MaskBounds() {
            Screen s=Screen.PrimaryScreen; Rectangle w=s.WorkingArea;double d=Native.Dpi()/96.0;
            int mw=Math.Min(w.Width,(int)Math.Round(width*d)),mh=Math.Min(w.Height,(int)Math.Round(height*d));
            int x=Math.Max(w.Left,w.Right-mw-(int)Math.Round(offsetX*d)),y=Math.Max(w.Top,w.Bottom-mh-(int)Math.Round(offsetY*d));
            return new Rectangle(x,y,mw,mh);
        }
        void Tick(object sender,EventArgs e) {
            if(!enabled)return;
            IntPtr desktop=Native.DesktopHost();
            if(desktop==IntPtr.Zero){if(window.Visible)window.Hide();return;}
            try {
                Rectangle r=MaskBounds();
                if(force||DateTime.UtcNow>=nextRefresh||window.Bounds!=r) {
                    nextRefresh=DateTime.UtcNow.AddSeconds(8);
                    Wallpaper wallpaper=Wallpaper.Read(Screen.PrimaryScreen.Bounds);
                    string stamp=wallpaper.Signature+"|"+r.ToString();
                    if(force||stamp!=signature){Bitmap bm=wallpaper.Draw(r);window.Bounds=r;window.SetImage(bm);signature=stamp;force=false;}
                }
                if(!window.Visible)window.Show();
                IntPtr h=window.Handle;
                if(Native.IsIconic(h)||!Native.IsWindowVisible(h))Native.ShowWindow(h,Native.SW_SHOWNOACTIVATE);
                // Insert immediately above the desktop's shell-view host, not above normal apps.
                IntPtr above=Native.GetWindow(desktop,Native.GW_HWNDPREV);
                if(above!=h) {
                    if(above==IntPtr.Zero || ((uint)Native.GetWindowLong(above,Native.GWL_EXSTYLE)&Native.WS_EX_TOPMOST)!=0) above=Native.HWND_NOTOPMOST;
                    Native.SetWindowPos(h,above,0,0,0,0,Native.SWP_NOMOVE|Native.SWP_NOSIZE|Native.SWP_NOACTIVATE|Native.SWP_NOOWNERZORDER);
                }
            } catch {
                // Do not cover desktop with an incorrect image if wallpaper changes mid-read.
                force=true;window.Hide();
            }
        }
        protected override void ExitThreadCore() {timer.Stop();timer.Dispose();tray.Visible=false;tray.Dispose();window.Dispose();base.ExitThreadCore();}
    }
    static class Program {
        static Icon GetAppIcon() {
            try {Icon i=Icon.ExtractAssociatedIcon(Application.ExecutablePath);if(i!=null)return i;}catch{}
            return (Icon)SystemIcons.Application.Clone();
        }
        // Render only this program's own windows for layout verification, never the user's desktop.
        static void LayoutCheck(Icon icon,string dir) {
            Directory.CreateDirectory(dir);
            Localization.Verify();
            using(SettingsDialog f=new SettingsDialog(icon,"en",320,94,0,0,true,false)) {
                f.ShowInTaskbar=false;f.Opacity=0;f.Show();Application.DoEvents();
                foreach(string lang in Localization.Codes) {
                    f.SelectLanguage(lang);Application.DoEvents();f.PerformLayout();f.VerifyLayout();
                    using(Bitmap bm=new Bitmap(f.Width,f.Height)) {
                        f.DrawToBitmap(bm,new Rectangle(0,0,bm.Width,bm.Height));
                        bm.Save(System.IO.Path.Combine(dir,"layout-"+lang+".png"),System.Drawing.Imaging.ImageFormat.Png);
                    }
                }
                f.SelectLanguage("en");f.VerifyLayout();f.Close();
            }
        }
        // Test the modal dialog used by the tray, including Save and reopening.
        static bool ModalCheck(Icon icon,string output) {
            Localization.Verify();
            string testKey=@"Software\WallpaperMask-ModalTest-"+Guid.NewGuid().ToString("N");
            try {
                using(RegistryKey key=Registry.CurrentUser.CreateSubKey(testKey)) {
                    key.SetValue("Language","ru");key.SetValue("Width",444,RegistryValueKind.DWord);
                    foreach(string target in new string[]{"he","ar","ru","ar","he","en"}) {
                        string previous=Localization.ReadLanguage(key,"en");
                        using(SettingsDialog f=new SettingsDialog(icon,previous,444,94,0,0,true,false)) {
                            f.ShowInTaskbar=false;f.Opacity=0;bool clicked=false,changed=false,layoutOk=false;
                            Timer t=new Timer();t.Interval=180;
                            t.Tick+=delegate{
                                if(!changed){changed=true;f.SelectLanguage(target);return;}
                                t.Stop();
                                if(f.Visible && f.Language==target){
                                    try{f.VerifyLayout();layoutOk=true;}catch{}
                                    clicked=true;((Button)f.AcceptButton).PerformClick();
                                }
                            };
                            t.Start();DialogResult result=f.ShowDialog();t.Dispose();
                            File.AppendAllText(output,previous+" -> "+target+" visible="+clicked+" layout="+layoutOk+" result="+result+" language="+f.Language+Environment.NewLine);
                            if(!clicked||!layoutOk||result!=DialogResult.OK||f.Language!=target)return false;
                            Localization.WriteLanguage(key,f.Language);
                        }
                        using(SettingsDialog reopened=new SettingsDialog(icon,Localization.ReadLanguage(key,"en"),444,94,0,0,true,false)) {
                            reopened.VerifyLayout();
                            if(reopened.Language!=target||reopened.MaskWidth!=444||(int)key.GetValue("Width")!=444)return false;
                        }
                    }
                }
                File.AppendAllText(output,"PASS: modal switching, Apply, saved language and reopening"+Environment.NewLine);
                return true;
            }finally{Registry.CurrentUser.DeleteSubKeyTree(testKey,false);}
        }

        [STAThread]static void Main(string[] args) {
            Native.EnableDpi();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            using(Icon icon=GetAppIcon()) {
                if(args.Length==2&&args[0]=="--modal-check"){Environment.ExitCode=ModalCheck(icon,args[1])?0:1;return;}
                if(args.Length==2&&args[0]=="--layout-check"){LayoutCheck(icon,args[1]);return;}
                bool created;
                using(System.Threading.Mutex m=new System.Threading.Mutex(true,@"Local\WallpaperMask",out created)) {
                    if(!created){MessageBox.Show(Localization.T(Localization.Read(),"WallpaperMask is already running. Open its tray icon.","WallpaperMask уже работает. Открой значок в трее."),"WallpaperMask",MessageBoxButtons.OK,MessageBoxIcon.Information,MessageBoxDefaultButton.Button1,Localization.DialogOptions(Localization.Read()));return;}
                    Application.Run(new MaskContext(icon,args.Length>0&&args[0]=="--settings"));
                    m.ReleaseMutex();
                }
            }
        }
    }
}
