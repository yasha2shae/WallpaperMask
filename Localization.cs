using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WallpaperMaskCommon {
    internal static class Localization {
        internal static readonly string[] Codes = {"en","ru","de","fr","es","it","pl","zh","ja","he","ar"};
        internal static readonly string[] Names = {"English","Русский","Deutsch","Français","Español","Italiano","Polski","简体中文","日本語","עברית","العربية"};
        static readonly Dictionary<string,string[]> Text = new Dictionary<string,string[]>(StringComparer.Ordinal) {
            {"WallpaperMask settings", new string[]{"WallpaperMask settings","Настройки WallpaperMask","WallpaperMask-Einstellungen","Paramètres de WallpaperMask","Configuración de WallpaperMask","Impostazioni di WallpaperMask","Ustawienia WallpaperMask","WallpaperMask 设置","WallpaperMask の設定","הגדרות WallpaperMask","إعدادات WallpaperMask"}},
            {"Hide the desktop watermark while keeping your wallpaper.", new string[]{"Hide the desktop watermark while keeping your wallpaper.","Скрывает надпись на рабочем столе, сохраняя обои.","Blendet das Desktop-Wasserzeichen aus, ohne das Hintergrundbild zu ändern.","Masquez le filigrane du bureau sans modifier le fond d’écran.","Oculta la marca de agua del escritorio sin cambiar el fondo.","Nasconde la filigrana sul desktop senza modificare lo sfondo.","Ukryj znak wodny na pulpicie bez zmiany tapety.","隐藏桌面水印，同时保留壁纸。","壁紙を変更せずにデスクトップの透かしを隠します。","הסתר את סימן המים בשולחן העבודה בלי לשנות את תמונת הרקע.","أخفِ العلامة المائية على سطح المكتب دون تغيير الخلفية."}},
            {"Language", new string[]{"Language","Язык","Sprache","Langue","Idioma","Lingua","Język","语言","言語","שפה","اللغة"}},
            {"Show mask", new string[]{"Show mask","Показывать маску","Maske anzeigen","Afficher le masque","Mostrar máscara","Mostra maschera","Pokaż maskę","显示遮罩","マスクを表示","הצג מסכה","إظهار القناع"}},
            {"Start with Windows", new string[]{"Start with Windows","Запускать при входе в Windows","Mit Windows starten","Démarrer avec Windows","Iniciar con Windows","Avvia con Windows","Uruchamiaj z systemem Windows","随 Windows 启动","Windows と同時に起動","הפעל עם Windows","التشغيل مع Windows"}},
            {"Mask area", new string[]{"Mask area","Область маски","Maskenbereich","Zone du masque","Área de la máscara","Area della maschera","Obszar maski","遮罩区域","マスク領域","אזור המסכה","منطقة القناع"}},
            {"Width", new string[]{"Width","Ширина","Breite","Largeur","Anchura","Larghezza","Szerokość","宽度","幅","רוחב","العرض"}},
            {"Height", new string[]{"Height","Высота","Höhe","Hauteur","Altura","Altezza","Wysokość","高度","高さ","גובה","الارتفاع"}},
            {"Right offset", new string[]{"Right offset","Отступ справа","Abstand rechts","Marge droite","Margen derecho","Distanza da destra","Odstęp od prawej","右侧偏移","右端からの距離","מרחק מימין","الإزاحة من اليمين"}},
            {"Bottom offset", new string[]{"Bottom offset","Отступ снизу","Abstand unten","Marge inférieure","Margen inferior","Distanza dal basso","Odstęp od dołu","底部偏移","下端からの距離","מרחק מלמטה","الإزاحة من الأسفل"}},
            {"Dimensions are logical pixels (100% display scale).", new string[]{"Dimensions are logical pixels (100% display scale).","Размеры указаны в логических пикселях (масштаб 100%).","Maße in logischen Pixeln (100 % Anzeigeskalierung).","Dimensions en pixels logiques (mise à l’échelle : 100 %).","Dimensiones en píxeles lógicos (escala de pantalla del 100 %).","Dimensioni in pixel logici (scala schermo 100%).","Wymiary w pikselach logicznych (skala ekranu 100%).","尺寸以逻辑像素为单位（显示缩放 100%）。","サイズは論理ピクセル単位です（表示倍率 100%）。","המידות בפיקסלים לוגיים (קנה מידה של 100%).","الأبعاد بالبكسل المنطقي (مقياس عرض 100٪)."}},
            {"Apply", new string[]{"Apply","Применить","Übernehmen","Appliquer","Aplicar","Applica","Zastosuj","应用","適用","החל","تطبيق"}},
            {"Cancel", new string[]{"Cancel","Отмена","Abbrechen","Annuler","Cancelar","Annulla","Anuluj","取消","キャンセル","ביטול","إلغاء"}},
            {"Settings…", new string[]{"Settings…","Настройки…","Einstellungen…","Paramètres…","Configuración…","Impostazioni…","Ustawienia…","设置…","設定…","הגדרות…","الإعدادات…"}},
            {"Refresh wallpaper", new string[]{"Refresh wallpaper","Обновить обои","Hintergrundbild aktualisieren","Actualiser le fond d’écran","Actualizar fondo","Aggiorna sfondo","Odśwież tapetę","刷新壁纸","壁紙を更新","רענן את תמונת הרקע","تحديث الخلفية"}},
            {"Exit (show watermark)", new string[]{"Exit (show watermark)","Выход (показать надпись)","Beenden (Wasserzeichen anzeigen)","Quitter (afficher le filigrane)","Salir (mostrar marca de agua)","Esci (mostra filigrana)","Zakończ (pokaż znak wodny)","退出（显示水印）","終了（透かしを表示）","יציאה (הצג סימן מים)","خروج (إظهار العلامة المائية)"}},
            {"WallpaperMask is already running. Open its tray icon.", new string[]{"WallpaperMask is already running. Open its tray icon.","WallpaperMask уже работает. Открой значок в трее.","WallpaperMask wird bereits ausgeführt. Öffnen Sie das Symbol im Infobereich.","WallpaperMask est déjà en cours d’exécution. Ouvrez son icône dans la zone de notification.","WallpaperMask ya está en ejecución. Abre su icono de la bandeja del sistema.","WallpaperMask è già in esecuzione. Apri l’icona nell’area di notifica.","WallpaperMask już działa. Otwórz jego ikonę w zasobniku systemowym.","WallpaperMask 已在运行。请打开系统托盘图标。","WallpaperMask は既に実行中です。通知領域のアイコンを開いてください。","WallpaperMask כבר פועל. פתח את הסמל שלו באזור ההודעות.","WallpaperMask قيد التشغيل بالفعل. افتح أيقونته في منطقة الإعلام."}},
            {"WallpaperMask — desktop watermark mask", new string[]{"WallpaperMask — desktop watermark mask","WallpaperMask — маска надписи на рабочем столе","WallpaperMask – Desktop-Wasserzeichenmaske","WallpaperMask – masque de filigrane du bureau","WallpaperMask – máscara de marca de agua del escritorio","WallpaperMask – maschera filigrana del desktop","WallpaperMask – maska znaku wodnego pulpitu","WallpaperMask — 桌面水印遮罩","WallpaperMask — デスクトップ透かしマスク","WallpaperMask — מסכת סימן מים בשולחן העבודה","WallpaperMask — قناع العلامة المائية لسطح المكتب"}},
            {"WallpaperMask Setup", new string[]{"WallpaperMask Setup","Установка WallpaperMask","WallpaperMask-Setup","Installation de WallpaperMask","Instalación de WallpaperMask","Installazione di WallpaperMask","Instalator WallpaperMask","WallpaperMask 安装程序","WallpaperMask セットアップ","התקנת WallpaperMask","تثبيت WallpaperMask"}},
            {"Version {0} · Install for the current Windows user", new string[]{"Version {0} · Install for the current Windows user","Версия {0} · Установка для текущего пользователя Windows","Version {0} · Installation für den aktuellen Windows-Benutzer","Version {0} · Installation pour l’utilisateur Windows actuel","Versión {0} · Instalación para el usuario actual de Windows","Versione {0} · Installazione per l’utente Windows corrente","Wersja {0} · Instalacja dla bieżącego użytkownika Windows","版本 {0} · 为当前 Windows 用户安装","バージョン {0} · 現在の Windows ユーザー用にインストール","גרסה {0} · התקנה עבור משתמש Windows הנוכחי","الإصدار {0} · التثبيت لمستخدم Windows الحالي"}},
            {"Version {0} · Update for the current Windows user", new string[]{"Version {0} · Update for the current Windows user","Версия {0} · Обновление для текущего пользователя Windows","Version {0} · Update für den aktuellen Windows-Benutzer","Version {0} · Mise à jour pour l’utilisateur Windows actuel","Versión {0} · Actualización para el usuario actual de Windows","Versione {0} · Aggiornamento per l’utente Windows corrente","Wersja {0} · Aktualizacja dla bieżącego użytkownika Windows","版本 {0} · 为当前 Windows 用户更新","バージョン {0} · 現在の Windows ユーザー用に更新","גרסה {0} · עדכון עבור משתמש Windows הנוכחי","الإصدار {0} · التحديث لمستخدم Windows الحالي"}},
            {"Installer and app language", new string[]{"Installer and app language","Язык установщика и приложения","Sprache für Setup und App","Langue de l’installation et de l’application","Idioma del instalador y la aplicación","Lingua del programma di installazione e dell’app","Język instalatora i aplikacji","安装程序和应用语言","セットアップとアプリの言語","שפת ההתקנה והיישום","لغة المثبّت والتطبيق"}},
            {"Installation options", new string[]{"Installation options","Параметры установки","Installationsoptionen","Options d’installation","Opciones de instalación","Opzioni di installazione","Opcje instalacji","安装选项","インストール オプション","אפשרויות התקנה","خيارات التثبيت"}},
            {"Create a desktop shortcut", new string[]{"Create a desktop shortcut","Создать ярлык на рабочем столе","Desktopverknüpfung erstellen","Créer un raccourci sur le bureau","Crear un acceso directo en el escritorio","Crea un collegamento sul desktop","Utwórz skrót na pulpicie","创建桌面快捷方式","デスクトップ ショートカットを作成","צור קיצור דרך בשולחן העבודה","إنشاء اختصار على سطح المكتب"}},
            {"Open WallpaperMask after setup", new string[]{"Open WallpaperMask after setup","Открыть WallpaperMask после установки","WallpaperMask nach der Installation öffnen","Ouvrir WallpaperMask après l’installation","Abrir WallpaperMask al finalizar","Apri WallpaperMask dopo l’installazione","Otwórz WallpaperMask po instalacji","安装后打开 WallpaperMask","セットアップ後に WallpaperMask を開く","פתח את WallpaperMask לאחר ההתקנה","فتح WallpaperMask بعد التثبيت"}},
            {"Install location", new string[]{"Install location","Папка установки","Installationsordner","Dossier d’installation","Carpeta de instalación","Cartella di installazione","Folder instalacji","安装位置","インストール先","תיקיית התקנה","مجلد التثبيت"}},
            {"No administrator rights needed. Your wallpaper is unchanged.", new string[]{"No administrator rights needed. Your wallpaper is unchanged.","Права администратора не нужны. Обои останутся без изменений.","Keine Administratorrechte erforderlich. Ihr Hintergrundbild bleibt unverändert.","Aucun droit d’administrateur requis. Votre fond d’écran reste inchangé.","No se necesitan permisos de administrador. Tu fondo no cambia.","Non sono necessari privilegi di amministratore. Lo sfondo non cambia.","Nie są wymagane uprawnienia administratora. Tapeta pozostaje bez zmian.","无需管理员权限。壁纸保持不变。","管理者権限は不要です。壁紙は変更されません。","אין צורך בהרשאות מנהל מערכת. תמונת הרקע לא תשתנה.","لا حاجة إلى صلاحيات المسؤول. ستظل خلفيتك دون تغيير."}},
            {"Your existing settings will be kept.", new string[]{"Your existing settings will be kept.","Текущие настройки будут сохранены.","Ihre vorhandenen Einstellungen bleiben erhalten.","Vos paramètres existants seront conservés.","Se conservará la configuración existente.","Le impostazioni esistenti verranno mantenute.","Istniejące ustawienia zostaną zachowane.","现有设置将被保留。","既存の設定は保持されます。","ההגדרות הקיימות יישמרו.","سيتم الاحتفاظ بالإعدادات الحالية."}},
            {"Finish", new string[]{"Finish","Готово","Fertigstellen","Terminer","Finalizar","Fine","Zakończ","完成","完了","סיום","إنهاء"}},
            {"Update", new string[]{"Update","Обновить","Aktualisieren","Mettre à jour","Actualizar","Aggiorna","Aktualizuj","更新","更新","עדכן","تحديث"}},
            {"Install", new string[]{"Install","Установить","Installieren","Installer","Instalar","Installa","Zainstaluj","安装","インストール","התקן","تثبيت"}},
            {"WallpaperMask is ready.", new string[]{"WallpaperMask is ready.","WallpaperMask готов к работе.","WallpaperMask ist einsatzbereit.","WallpaperMask est prêt.","WallpaperMask está listo.","WallpaperMask è pronto.","WallpaperMask jest gotowy.","WallpaperMask 已就绪。","WallpaperMask の準備ができました。","WallpaperMask מוכן לשימוש.","WallpaperMask جاهز للاستخدام."}},
            {"Click Finish to open the application.", new string[]{"Click Finish to open the application.","Нажмите «Готово», чтобы открыть приложение.","Klicken Sie auf „Fertigstellen“, um die App zu öffnen.","Cliquez sur Terminer pour ouvrir l’application.","Haz clic en Finalizar para abrir la aplicación.","Fai clic su Fine per aprire l’applicazione.","Kliknij Zakończ, aby otworzyć aplikację.","单击“完成”打开应用。","［完了］をクリックしてアプリを開きます。","לחץ על סיום כדי לפתוח את היישום.","انقر على إنهاء لفتح التطبيق."}},
            {"Click Finish to close setup.", new string[]{"Click Finish to close setup.","Нажмите «Готово», чтобы закрыть установщик.","Klicken Sie auf „Fertigstellen“, um das Setup zu schließen.","Cliquez sur Terminer pour fermer l’installation.","Haz clic en Finalizar para cerrar el instalador.","Fai clic su Fine per chiudere il programma di installazione.","Kliknij Zakończ, aby zamknąć instalator.","单击“完成”关闭安装程序。","［完了］をクリックしてセットアップを閉じます。","לחץ על סיום כדי לסגור את תוכנית ההתקנה.","انقر على إنهاء لإغلاق المثبّت."}},
            {"Setup could not finish: ", new string[]{"Setup could not finish: ","Не удалось завершить установку: ","Setup konnte nicht abgeschlossen werden: ","Impossible de terminer l’installation : ","No se pudo completar la instalación: ","Impossibile completare l’installazione: ","Nie udało się ukończyć instalacji: ","安装未能完成：","セットアップを完了できませんでした: ","לא ניתן להשלים את ההתקנה: ","تعذر إكمال التثبيت: "}},
            {"Remove WallpaperMask? Your mask geometry will be kept for future installations.", new string[]{"Remove WallpaperMask? Your mask geometry will be kept for future installations.","Удалить WallpaperMask? Размеры маски сохранятся для последующей установки.","WallpaperMask entfernen? Die Maskengeometrie bleibt für spätere Installationen erhalten.","Supprimer WallpaperMask ? Les dimensions du masque seront conservées pour les installations futures.","¿Quitar WallpaperMask? Se conservarán las dimensiones de la máscara para futuras instalaciones.","Rimuovere WallpaperMask? Le dimensioni della maschera saranno mantenute per le installazioni future.","Usunąć WallpaperMask? Wymiary maski zostaną zachowane na przyszłość.","卸载 WallpaperMask？遮罩尺寸和位置将保留以供将来安装使用。","WallpaperMask を削除しますか？マスクのサイズと位置は今後のインストール用に保存されます。","להסיר את WallpaperMask? מידות המסכה יישמרו להתקנות עתידיות.","هل تريد إزالة WallpaperMask؟ ستُحفظ أبعاد القناع وموقعه للتثبيت مستقبلاً."}},
            {"WallpaperMask was removed. The original watermark is visible again.", new string[]{"WallpaperMask was removed. The original watermark is visible again.","WallpaperMask удалён. Исходная надпись снова отображается.","WallpaperMask wurde entfernt. Das ursprüngliche Wasserzeichen ist wieder sichtbar.","WallpaperMask a été supprimé. Le filigrane d’origine est de nouveau visible.","WallpaperMask se ha eliminado. La marca de agua original vuelve a ser visible.","WallpaperMask è stato rimosso. La filigrana originale è di nuovo visibile.","Usunięto WallpaperMask. Oryginalny znak wodny jest ponownie widoczny.","WallpaperMask 已卸载。原始水印恢复显示。","WallpaperMask を削除しました。元の透かしが再び表示されます。","WallpaperMask הוסר. סימן המים המקורי מוצג שוב.","تمت إزالة WallpaperMask. تظهر العلامة المائية الأصلية مرة أخرى."}},
        };
        internal static string Normalize(string value) {
            if(String.IsNullOrEmpty(value))return "en";
            string s=value.ToLowerInvariant().Split('-','_')[0];
            if(s=="iw")s="he";
            return Array.IndexOf(Codes,s)>=0?s:"en";
        }
        internal static string SystemLanguage(){return Normalize(CultureInfo.CurrentUICulture.Name);}
        internal static int Index(string language){return Array.IndexOf(Codes,Normalize(language));}
        internal static string At(int index){return index>=0&&index<Codes.Length?Codes[index]:SystemLanguage();}
        internal static bool IsRtl(string language){return language=="he"||language=="ar";}
        internal static string Read(){
            using(RegistryKey k=Registry.CurrentUser.OpenSubKey(@"Software\WallpaperMask"))
                return ReadLanguage(k,SystemLanguage());
        }
        internal static string ReadLanguage(RegistryKey key,string fallback){return Normalize(key==null?fallback:Convert.ToString(key.GetValue("Language",fallback)));}
        internal static void WriteLanguage(RegistryKey key,string language){key.SetValue("Language",Normalize(language),RegistryValueKind.String);}
        internal static string T(string lang,string en,string ru){
            string[] row;
            if(Text.TryGetValue(en,out row))return row[Index(lang)];
            return Normalize(lang)=="ru"?ru:en;
        }
        internal static Font UiFont(float size,FontStyle style,bool header){
            string name=header?"Segoe UI Variable Display":"Segoe UI Variable Text";
            try{using(FontFamily family=new FontFamily(name)){return new Font(family,size,style,GraphicsUnit.Point);}}catch(ArgumentException){return new Font(header?"Segoe UI Semibold":"Segoe UI",size,style,GraphicsUnit.Point);}
        }
        internal static MessageBoxOptions DialogOptions(string lang){
            return IsRtl(lang)?MessageBoxOptions.RtlReading|MessageBoxOptions.RightAlign:(MessageBoxOptions)0;
        }
        internal static void Verify(){
            if(Codes.Length!=11||Names.Length!=11||Normalize("de-DE")!="de"||Normalize("zh-CN")!="zh"||Normalize("he-IL")!="he"||Normalize("ar-SA")!="ar"||Normalize("ko-KR")!="en")throw new InvalidOperationException("Locale selection failed.");
            foreach(var row in Text) {
                if(row.Value.Length!=Codes.Length)throw new InvalidOperationException(row.Key);
                foreach(string value in row.Value)if(String.IsNullOrWhiteSpace(value))throw new InvalidOperationException(row.Key);
            }
        }
    }
    internal sealed class ModernLayout {
        readonly Dictionary<Control,Rectangle> bounds=new Dictionary<Control,Rectangle>();
        readonly Dictionary<Label,ContentAlignment> labels=new Dictionary<Label,ContentAlignment>();
        readonly Dictionary<Control,RightToLeft> original=new Dictionary<Control,RightToLeft>();
        static readonly Color Border=Color.FromArgb(225,225,225);
        [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int value,int size);
        internal void Capture(Form f){CaptureChildren(f);f.HandleCreated+=delegate{RoundWindow(f);};if(f.IsHandleCreated)RoundWindow(f);}
        static void RoundWindow(Form f){try{int corner=2;DwmSetWindowAttribute(f.Handle,33,ref corner,4);}catch{}}
        void CaptureChildren(Control p){
            foreach(Control c in p.Controls){
                bounds[c]=c.Bounds;original[c]=c.RightToLeft;
                if(c is Label)labels[(Label)c]=((Label)c).TextAlign;
                if(c is Panel || c is Button)Round(c,c is Panel?8:5);
                if(c is Panel)c.Paint+=delegate(object sender,PaintEventArgs e){Control panel=(Control)sender;using(Pen pen=new Pen(Border))e.Graphics.DrawRectangle(pen,0,0,panel.Width-1,panel.Height-1);};
                if(c is Panel)CaptureChildren(c);
            }
        }
        static void Round(Control c,int radius){
            if(c.Width<2||c.Height<2)return;
            float d=Math.Max(2,Math.Min(Math.Min(c.Width,c.Height),radius*2));float w=c.Width,h=c.Height;
            using(GraphicsPath p=new GraphicsPath()){
                p.AddArc(0,0,d,d,180,90);p.AddArc(w-d,0,d,d,270,90);p.AddArc(w-d,h-d,d,d,0,90);p.AddArc(0,h-d,d,d,90,90);p.CloseFigure();
                Region old=c.Region;c.Region=new Region(p);if(old!=null)old.Dispose();
            }
        }
        static ContentAlignment Mirror(ContentAlignment a){
            switch(a){case ContentAlignment.TopLeft:return ContentAlignment.TopRight;case ContentAlignment.TopRight:return ContentAlignment.TopLeft;case ContentAlignment.MiddleLeft:return ContentAlignment.MiddleRight;case ContentAlignment.MiddleRight:return ContentAlignment.MiddleLeft;case ContentAlignment.BottomLeft:return ContentAlignment.BottomRight;case ContentAlignment.BottomRight:return ContentAlignment.BottomLeft;default:return a;}
        }
        internal void Apply(Form f,string lang){
            bool rtl=Localization.IsRtl(lang);
            f.SuspendLayout();
            try{
                // Mirror logical bounds explicitly, including nested cards. Paths and numeric values remain LTR.
                // Do not change the live Form.RightToLeft property: WinForms recreates its handle and cancels modal dialogs. Child controls are mirrored explicitly.
                foreach(var item in bounds){
                    Control c=item.Key;Rectangle b=item.Value;
                    c.Bounds=rtl?new Rectangle(c.Parent.ClientSize.Width-b.Right,b.Y,b.Width,b.Height):b;
                    c.RightToLeft=(c is TextBox||c is NumericUpDown)?RightToLeft.No:(rtl?RightToLeft.Yes:RightToLeft.No);
                    Label l=c as Label;if(l!=null)l.TextAlign=labels[l]; // WinForms mirrors label alignment with RightToLeft.Yes.
                }
            }finally{f.ResumeLayout(true);}
        }
        internal void Verify(Form f,string lang){
            bool rtl=Localization.IsRtl(lang);
            foreach(var item in bounds){Control c=item.Key;Rectangle b=item.Value;int x=rtl?c.Parent.ClientSize.Width-b.Right:b.X;if(c.Left!=x||c.Top!=b.Y)throw new InvalidOperationException("Layout position mismatch: "+lang);}
        }
    }
}
