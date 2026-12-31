using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;
using System.Net.Http;

internal static class Program
{
    static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PCPowerTimer");
    static readonly string StatePath = Path.Combine(Root, "timer.json");
    static readonly string LanguagePath = Path.Combine(Root, "language.txt");
    static readonly string ThemePath = Path.Combine(Root, "theme.txt");
    const string CurrentVersion = "1.2.2";
    static readonly string[] Langs = { "RU", "EN", "ES", "ZH", "JA", "DE", "FR", "PT", "IT" };
    static readonly string[] LanguageNames = { "Русский", "English", "Español", "简体中文", "日本語", "Deutsch", "Français", "Português", "Italiano" };
    static string lang = "EN";

    static string DetectLanguage()
    {
        try {
            if (File.Exists(LanguagePath)) {
                string saved = File.ReadAllText(LanguagePath).Trim().ToUpperInvariant();
                if (Langs.Contains(saved)) return saved;
            }
        } catch {}
        string culture = CultureInfo.CurrentUICulture.Name;
        if (string.IsNullOrWhiteSpace(culture)) culture = CultureInfo.CurrentCulture.Name;
        string code = culture.Split('-')[0].ToLowerInvariant();
        return code switch {
            "ru" => "RU", "en" => "EN", "es" => "ES", "zh" => "ZH",
            "ja" => "JA", "de" => "DE", "fr" => "FR", "pt" => "PT",
            "it" => "IT", _ => "EN"
        };
    }

    static void SaveLanguage()
    {
        try { File.WriteAllText(LanguagePath, lang); } catch {}
    }

    [STAThread]
    static void Main(string[] args)
    {
        Directory.CreateDirectory(Root);
        if (args.Length > 0 && args[0] == "--worker")
        {
            if (args.Length >= 4) Worker(long.Parse(args[1]), args[2], args[3]);
            return;
        }
        lang = DetectLanguage();
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    static string T(string key) => Texts[lang].TryGetValue(key, out var value) ? value : key;

    static readonly System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string,string>> Texts = new()
    {
      ["RU"] = new() { ["title"]="PC Power Timer Pro",["settings"]="Настройки",["language"]="Язык",["action"]="Действие",["shutdown"]="Выключение",["restart"]="Перезагрузка",["sleep"]="Сон",["bios"]="BIOS / UEFI",["duration"]="Через",["hours"]="Часы",["minutes"]="Минуты",["start"]="Запустить таймер",["cancel"]="Отменить",["ready"]="Готово к работе",["active"]="Таймер активен",["cancelled"]="Таймер отменён",["started"]="Таймер запущен",["invalid"]="Укажите время больше нуля.",["warning"]="Сохраните открытые документы перед выполнением действия.",["five"]="До выполнения осталось 5 минут.",["one"]="До выполнения осталась 1 минута.",["done"]="Время вышло. Выполняется действие.",["update_available"]="Доступно обновление. Новая версия:",["update_question"]="Открыть страницу загрузки?" },
      ["EN"] = new() { ["title"]="PC Power Timer Pro",["settings"]="Settings",["language"]="Language",["action"]="Action",["shutdown"]="Shut down",["restart"]="Restart",["sleep"]="Sleep",["bios"]="BIOS / UEFI",["duration"]="In",["hours"]="Hours",["minutes"]="Minutes",["start"]="Start timer",["cancel"]="Cancel",["ready"]="Ready",["active"]="Timer is active",["cancelled"]="Timer cancelled",["started"]="Timer started",["invalid"]="Enter a duration greater than zero.",["warning"]="Save your open work before the action runs.",["five"]="5 minutes remaining.",["one"]="1 minute remaining.",["done"]="Time is up. Executing action.",["update_available"]="An update is available. Latest version:",["update_question"]="Open the download page?" },
      ["ES"] = new() { ["title"]="PC Power Timer Pro",["settings"]="Configuración",["language"]="Idioma",["action"]="Acción",["shutdown"]="Apagar",["restart"]="Reiniciar",["sleep"]="Suspender",["bios"]="BIOS / UEFI",["duration"]="Dentro de",["hours"]="Horas",["minutes"]="Minutos",["start"]="Iniciar temporizador",["cancel"]="Cancelar",["ready"]="Listo",["active"]="Temporizador activo",["cancelled"]="Temporizador cancelado",["started"]="Temporizador iniciado",["invalid"]="Indique una duración mayor que cero.",["warning"]="Guarde su trabajo antes de ejecutar la acción.",["five"]="Quedan 5 minutos.",["one"]="Queda 1 minuto.",["done"]="Tiempo agotado. Ejecutando acción.",["update_available"]="Hay una actualización disponible. Nueva versión:",["update_question"]="¿Abrir la página de descarga?" },
      ["ZH"] = new() { ["title"]="PC Power Timer Pro",["settings"]="设置",["language"]="语言",["action"]="操作",["shutdown"]="关机",["restart"]="重启",["sleep"]="睡眠",["bios"]="BIOS / UEFI",["duration"]="倒计时",["hours"]="小时",["minutes"]="分钟",["start"]="启动定时器",["cancel"]="取消",["ready"]="就绪",["active"]="定时器运行中",["cancelled"]="定时器已取消",["started"]="定时器已启动",["invalid"]="请输入大于零的时间。",["warning"]="执行操作前请保存所有文件。",["five"]="还剩 5 分钟。",["one"]="还剩 1 分钟。",["done"]="时间到，正在执行操作。",["update_available"]="有可用更新。最新版本：",["update_question"]="打开下载页面吗？" },
      ["JA"] = new() { ["title"]="PC Power Timer Pro",["settings"]="設定",["language"]="言語",["action"]="動作",["shutdown"]="シャットダウン",["restart"]="再起動",["sleep"]="スリープ",["bios"]="BIOS / UEFI",["duration"]="実行まで",["hours"]="時間",["minutes"]="分",["start"]="タイマー開始",["cancel"]="キャンセル",["ready"]="準備完了",["active"]="タイマー動作中",["cancelled"]="タイマーを解除しました",["started"]="タイマーを開始しました",["invalid"]="0 より大きい時間を入力してください。",["warning"]="実行前に作業中のファイルを保存してください。",["five"]="残り 5 分です。",["one"]="残り 1 分です。",["done"]="時間になりました。動作を実行します。",["update_available"]="アップデートがあります。最新バージョン：",["update_question"]="ダウンロードページを開きますか？" },
      ["DE"] = new() { ["title"]="PC Power Timer Pro",["settings"]="Einstellungen",["language"]="Sprache",["action"]="Aktion",["shutdown"]="Herunterfahren",["restart"]="Neustart",["sleep"]="Energie sparen",["bios"]="BIOS / UEFI",["duration"]="In",["hours"]="Stunden",["minutes"]="Minuten",["start"]="Timer starten",["cancel"]="Abbrechen",["ready"]="Bereit",["active"]="Timer läuft",["cancelled"]="Timer abgebrochen",["started"]="Timer gestartet",["invalid"]="Bitte eine Dauer größer als null eingeben.",["warning"]="Bitte speichern Sie Ihre offenen Dateien vor der Aktion.",["five"]="Noch 5 Minuten.",["one"]="Noch 1 Minute.",["done"]="Zeit abgelaufen. Aktion wird ausgeführt.",["update_available"]="Ein Update ist verfügbar. Neue Version:",["update_question"]="Downloadseite öffnen?" },
      ["FR"] = new() { ["title"]="PC Power Timer Pro",["settings"]="Paramètres",["language"]="Langue",["action"]="Action",["shutdown"]="Éteindre",["restart"]="Redémarrer",["sleep"]="Veille",["bios"]="BIOS / UEFI",["duration"]="Dans",["hours"]="Heures",["minutes"]="Minutes",["start"]="Démarrer le minuteur",["cancel"]="Annuler",["ready"]="Prêt",["active"]="Minuteur actif",["cancelled"]="Minuteur annulé",["started"]="Minuteur démarré",["invalid"]="Saisissez une durée supérieure à zéro.",["warning"]="Enregistrez vos documents avant l’exécution de l’action.",["five"]="Il reste 5 minutes.",["one"]="Il reste 1 minute.",["done"]="Le temps est écoulé. Exécution de l’action.",["update_available"]="Une mise à jour est disponible. Nouvelle version :",["update_question"]="Ouvrir la page de téléchargement ?" },
      ["PT"] = new() { ["title"]="PC Power Timer Pro",["settings"]="Configurações",["language"]="Idioma",["action"]="Ação",["shutdown"]="Desligar",["restart"]="Reiniciar",["sleep"]="Suspender",["bios"]="BIOS / UEFI",["duration"]="Em",["hours"]="Horas",["minutes"]="Minutos",["start"]="Iniciar temporizador",["cancel"]="Cancelar",["ready"]="Pronto",["active"]="Temporizador ativo",["cancelled"]="Temporizador cancelado",["started"]="Temporizador iniciado",["invalid"]="Introduza uma duração superior a zero.",["warning"]="Guarde os seus documentos antes da execução da ação.",["five"]="Faltam 5 minutos.",["one"]="Falta 1 minuto.",["done"]="O tempo terminou. A executar a ação.",["update_available"]="Está disponível uma atualização. Nova versão:",["update_question"]="Abrir a página de transferência?" },
      ["IT"] = new() { ["title"]="PC Power Timer Pro",["settings"]="Impostazioni",["language"]="Lingua",["action"]="Azione",["shutdown"]="Arresta",["restart"]="Riavvia",["sleep"]="Sospensione",["bios"]="BIOS / UEFI",["duration"]="Tra",["hours"]="Ore",["minutes"]="Minuti",["start"]="Avvia timer",["cancel"]="Annulla",["ready"]="Pronto",["active"]="Timer attivo",["cancelled"]="Timer annullato",["started"]="Timer avviato",["invalid"]="Inserisci una durata maggiore di zero.",["warning"]="Salva i documenti aperti prima di eseguire l'azione.",["five"]="Mancano 5 minuti.",["one"]="Manca 1 minuto.",["done"]="Tempo scaduto. Esecuzione dell'azione.",["update_available"]="È disponibile un aggiornamento. Nuova versione:",["update_question"]="Aprire la pagina di download?" }
    };

    sealed class TimerState { public int Pid {get;set;} public long End {get;set;} public string Action {get;set;} = ""; }

    static TimerState? ReadState()
    {
        try { if (File.Exists(StatePath)) { var s=JsonSerializer.Deserialize<TimerState>(File.ReadAllText(StatePath)); if(s != null && s.End > DateTimeOffset.UtcNow.ToUnixTimeSeconds() && ProcessExists(s.Pid)) return s; } } catch {}
        try { File.Delete(StatePath); } catch {}
        return null;
    }
    static bool ProcessExists(int pid) { try { using var p=Process.GetProcessById(pid); return !p.HasExited; } catch { return false; } }

    static void Worker(long end, string action, string language)
    {
        lang = Langs.Contains(language) ? language : "EN";
        using var tray = new NotifyIcon { Icon=SystemIcons.Application, Visible=true };
        bool five=false, one=false;
        while (DateTimeOffset.UtcNow.ToUnixTimeSeconds() < end)
        {
            long left=end-DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if(left <= 300 && !five) { tray.BalloonTipTitle=T("title"); tray.BalloonTipText=T("five"); tray.ShowBalloonTip(3500); five=true; }
            if(left <= 60 && !one) { tray.BalloonTipTitle=T("title"); tray.BalloonTipText=T("one"); tray.ShowBalloonTip(3500); one=true; }
            Thread.Sleep(500);
        }
        tray.BalloonTipTitle=T("title"); tray.BalloonTipText=T("done"); tray.ShowBalloonTip(2500);
        Thread.Sleep(700);
        try {
            switch(action) {
                case "shutdown": Process.Start(new ProcessStartInfo("shutdown.exe","/s /t 0") { CreateNoWindow=true, UseShellExecute=false }); break;
                case "restart": Process.Start(new ProcessStartInfo("shutdown.exe","/r /t 0") { CreateNoWindow=true, UseShellExecute=false }); break;
                case "bios": Process.Start(new ProcessStartInfo("shutdown.exe","/r /fw /t 0") { UseShellExecute=true, Verb="runas" }); break;
                case "sleep": SetSuspendState(false, false, false); break;
            }
        } catch {}
        try { File.Delete(StatePath); } catch {}
    }
    [DllImport("powrprof.dll", SetLastError=true)] static extern bool SetSuspendState(bool hibernate, bool forceCritical, bool disableWakeEvent);

    sealed class MainForm : Form
    {
        NumericUpDown hours = new(), minutes = new();
        Label status = new(), remaining = new();
        Button start = new(), cancel = new(), themeButton = new(), updateButton = new(), settingsButton = new();
        Button[] actionButtons = new Button[4];
        Panel header = new(), footer = new();
        Label heading = new(), versionLabel = new(), actionTitle = new(), durationTitle = new();
        PictureBox logo = new();
        bool darkTheme = true;
        System.Windows.Forms.Timer clock = new();
        string selectedAction = "shutdown";
        readonly Color accent = Color.FromArgb(25, 137, 245);

        public MainForm()
        {
            Text=T("title");
            string executableIcon=Path.Combine(AppContext.BaseDirectory,"app.ico");
            if(File.Exists(executableIcon)) { try { Icon=new Icon(executableIcon); } catch { Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath)!; } }
            else { Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath)!; }
            darkTheme=LoadTheme(); ClientSize=new Size(760,700); MinimumSize=new Size(760,700); MaximumSize=new Size(760,700);
            FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false; StartPosition=FormStartPosition.CenterScreen;
            AutoScaleMode=AutoScaleMode.Dpi; Font=new Font("Segoe UI",10);
            BuildInterface(); ApplyTheme(); RefreshText(); UpdateState();
            clock.Interval=1000; clock.Tick+=(_,_)=>UpdateState(); clock.Start();
            Shown+=async (_,_)=>await CheckForUpdatesAsync(false);
        }

        void BuildInterface()
        {
            header=new Panel { Location=new Point(0,0), Size=new Size(760,104) };
            Controls.Add(header);
            string iconPath=Path.Combine(AppContext.BaseDirectory,"app.png");
            if(File.Exists(iconPath))
            {
                try { logo.Image=Image.FromFile(iconPath); } catch {}
            }
            logo.SizeMode=PictureBoxSizeMode.Zoom; logo.Location=new Point(24,16); logo.Size=new Size(72,72);
            header.Controls.Add(logo);
            heading=new Label { Text="PC Power Timer Pro", Font=new Font("Segoe UI Semibold",21), AutoSize=false, Size=new Size(470,42), Location=new Point(112,12) };
            header.Controls.Add(heading);
            versionLabel=new Label { Text="v"+CurrentVersion, Font=new Font("Segoe UI",10), AutoSize=false, Size=new Size(180,24), Location=new Point(115,58) };
            header.Controls.Add(versionLabel);
            themeButton.Text="☀"; themeButton.SetBounds(675,25,58,48); themeButton.Font=new Font("Segoe UI Symbol",22); themeButton.TextAlign=ContentAlignment.MiddleCenter; themeButton.Padding=Padding.Empty;
            themeButton.FlatStyle=FlatStyle.Flat; themeButton.FlatAppearance.BorderSize=0;
            themeButton.Click+=(_,_)=>{darkTheme=!darkTheme;SaveTheme();ApplyTheme();}; header.Controls.Add(themeButton);

            actionTitle=new Label { Text=T("action"), Font=new Font("Segoe UI Semibold",15), Location=new Point(30,120), AutoSize=true };
            Controls.Add(actionTitle);
            string[] captions={T("shutdown"),T("restart"),T("sleep"),T("bios")};
            string[] glyphs={"⏻","↻","☾","▣"};
            for(int i=0;i<4;i++)
            {
                int x=30+(i%2)*355, y=158+(i/2)*94;
                var b=new Button { Text=glyphs[i]+"   "+captions[i], Font=new Font("Segoe UI Semibold",13), TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(20,0,8,0), Location=new Point(x,y), Size=new Size(340,80), FlatStyle=FlatStyle.Flat, Tag=new[]{"shutdown","restart","sleep","bios"}[i] };
                b.FlatAppearance.BorderSize=1; b.Click+=(_,_)=>SelectAction((string)b.Tag!);
                actionButtons[i]=b; Controls.Add(b);
            }

            durationTitle=new Label { Text=T("duration"), Font=new Font("Segoe UI Semibold",13), Location=new Point(30,365), AutoSize=true };
            Controls.Add(durationTitle);
            hours.SetBounds(30,397,105,40); hours.Maximum=999; hours.Font=new Font("Segoe UI",13); hours.TextAlign=HorizontalAlignment.Center; Controls.Add(hours);
            minutes.SetBounds(150,397,105,40); minutes.Maximum=59; minutes.Font=new Font("Segoe UI",13); minutes.TextAlign=HorizontalAlignment.Center; Controls.Add(minutes);
            var hLabel=new Label { Text=T("hours"), Location=new Point(30,438), AutoSize=true, Font=new Font("Segoe UI",8) }; Controls.Add(hLabel);
            var mLabel=new Label { Text=T("minutes"), Location=new Point(150,438), AutoSize=true, Font=new Font("Segoe UI",8) }; Controls.Add(mLabel);

            start.Text=T("start"); start.SetBounds(285,397,220,42); start.Font=new Font("Segoe UI Semibold",11); start.FlatStyle=FlatStyle.Flat; start.Click+=StartTimer; Controls.Add(start);
            cancel.Text=T("cancel"); cancel.SetBounds(520,397,210,42); cancel.FlatStyle=FlatStyle.Flat; cancel.Click+=CancelTimer; Controls.Add(cancel);

            var divider=new Label { BorderStyle=BorderStyle.Fixed3D, Location=new Point(30,468), Size=new Size(700,2) }; Controls.Add(divider);
            status.SetBounds(30,482,700,25); status.Font=new Font("Segoe UI",11); Controls.Add(status);
            remaining.SetBounds(30,510,700,22); remaining.Font=new Font("Segoe UI Semibold",10); Controls.Add(remaining);

            footer=new Panel { Location=new Point(0,ClientSize.Height-80), Size=new Size(760,80), Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Bottom };
            Controls.Add(footer);
            updateButton.Text="●   GitHub  ·  "+(lang=="RU"?"Проверить обновления":"Check for updates");
            updateButton.SetBounds(24,15,350,42); updateButton.Anchor=AnchorStyles.Left|AnchorStyles.Top; updateButton.FlatStyle=FlatStyle.Flat;
            updateButton.Click+=async (_,_)=>await CheckForUpdatesAsync(true); footer.Controls.Add(updateButton);
            settingsButton.Text="⚙   "+T("settings"); settingsButton.SetBounds(545,15,190,42); settingsButton.Anchor=AnchorStyles.Right|AnchorStyles.Top;
            settingsButton.FlatStyle=FlatStyle.Flat; settingsButton.Click+=(_,_)=>OpenSettings(); footer.Controls.Add(settingsButton);
            SelectAction("shutdown");
        }

        void SelectAction(string key)
        {
            selectedAction=key;
            string[] keys={"shutdown","restart","sleep","bios"};
            for(int i=0;i<4;i++)
            {
                bool active=keys[i]==key;
                actionButtons[i].BackColor=active?Color.FromArgb(24,83,145):(darkTheme?Color.FromArgb(29,40,65):Color.White);
                actionButtons[i].ForeColor=active?Color.FromArgb(125,205,255):(darkTheme?Color.White:Color.FromArgb(30,43,65));
                actionButtons[i].FlatAppearance.BorderColor=active?accent:(darkTheme?Color.FromArgb(65,82,117):Color.FromArgb(190,202,220));
            }
        }

        void OpenSettings()
        {
            using var dialog=new Form { Text=T("settings"), ClientSize=new Size(390,190), FormBorderStyle=FormBorderStyle.FixedDialog, StartPosition=FormStartPosition.CenterParent, MaximizeBox=false, MinimizeBox=false, Font=Font };
            Color dlgBg=darkTheme?Color.FromArgb(18,27,48):Color.FromArgb(245,248,253);
            Color dlgFg=darkTheme?Color.White:Color.FromArgb(25,39,62);
            dialog.BackColor=dlgBg; dialog.ForeColor=dlgFg;
            var label=new Label { Text=T("language"), Location=new Point(22,25), AutoSize=true };
            var combo=new ComboBox { Location=new Point(22,58), Size=new Size(345,32), DropDownStyle=ComboBoxStyle.DropDownList };
            combo.Items.AddRange(LanguageNames.Cast<object>().ToArray()); combo.SelectedIndex=Array.IndexOf(Langs,lang);
            var note=new Label { Text=lang=="RU"?"Здесь будут появляться новые настройки в будущих версиях.":"More settings will be added here in future versions.", Location=new Point(22,105), Size=new Size(345,38), ForeColor=Color.Gray };
            var ok=new Button { Text="OK", DialogResult=DialogResult.OK, Location=new Point(277,150), Size=new Size(90,28) };
            dialog.Controls.AddRange(new Control[]{label,combo,note,ok}); dialog.AcceptButton=ok;
            if(dialog.ShowDialog(this)==DialogResult.OK && combo.SelectedIndex>=0)
            {
                lang=Langs[combo.SelectedIndex]; SaveLanguage(); RefreshText();
            }
        }

        void RefreshText()
        {
            Text=T("title");
            string[] captions={T("shutdown"),T("restart"),T("sleep"),T("bios")};
            string[] glyphs={"⏻","↻","☾","▣"};
            for(int i=0;i<4;i++) actionButtons[i].Text=glyphs[i]+"   "+captions[i];
            actionTitle.Text=T("action"); durationTitle.Text=T("duration");
            start.Text=T("start"); cancel.Text=T("cancel"); settingsButton.Text="⚙   "+T("settings");
            updateButton.Text=(lang=="RU"?"●   GitHub  ·  Проверить обновления":"●   GitHub  ·  Check for updates");
            if(status.Text.Length==0 || status.Text==T("ready")) status.Text=T("ready");
            SelectAction(selectedAction);
        }

        void StartTimer(object? sender, EventArgs e)
        {
            long seconds=(long)hours.Value*3600+(long)minutes.Value*60;
            if(seconds<=0){MessageBox.Show(T("invalid"),T("title"),MessageBoxButtons.OK,MessageBoxIcon.Warning);return;}
            if(ReadState()!=null){MessageBox.Show(T("active"),T("title"));return;}
            MessageBox.Show(T("warning"),T("title"),MessageBoxButtons.OK,MessageBoxIcon.Information);
            long end=DateTimeOffset.UtcNow.ToUnixTimeSeconds()+seconds;
            var p=Process.Start(new ProcessStartInfo(Application.ExecutablePath,$"--worker {end} {selectedAction} {lang}"){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden});
            if(p!=null){File.WriteAllText(StatePath,JsonSerializer.Serialize(new TimerState{Pid=p.Id,End=end,Action=selectedAction}));status.Text=T("started");UpdateState();}
        }

        void CancelTimer(object? sender, EventArgs e)
        {
            var state=ReadState(); if(state==null){status.Text=T("ready");return;}
            try{Process.GetProcessById(state.Pid).Kill(true);}catch{}
            try{File.Delete(StatePath);}catch{}
            status.Text=T("cancelled"); remaining.Text="";
        }

        void UpdateState()
        {
            var state=ReadState();
            if(state==null){cancel.Enabled=false;remaining.Text="";return;}
            cancel.Enabled=true; long left=Math.Max(0,state.End-DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            remaining.Text=$"{T("active")}: {TimeSpan.FromSeconds(left):hh\\:mm\\:ss}";
        }

        bool LoadTheme(){try{return !File.Exists(ThemePath)||File.ReadAllText(ThemePath).Trim().Equals("dark",StringComparison.OrdinalIgnoreCase);}catch{return true;}}
        void SaveTheme(){try{File.WriteAllText(ThemePath,darkTheme?"dark":"light");}catch{}}
        void ApplyTheme()
        {
            Color bg=darkTheme?Color.FromArgb(12,19,37):Color.FromArgb(243,247,253);
            Color fg=darkTheme?Color.FromArgb(235,241,252):Color.FromArgb(25,39,62);
            Color panel=darkTheme?Color.FromArgb(19,29,52):Color.FromArgb(231,238,249);
            BackColor=bg; ForeColor=fg;
            header.BackColor=panel; footer.BackColor=panel;
            heading.ForeColor=Color.White; versionLabel.ForeColor=darkTheme?Color.FromArgb(155,174,207):Color.FromArgb(92,112,145);
            actionTitle.ForeColor=fg; durationTitle.ForeColor=fg; status.ForeColor=fg; remaining.ForeColor=accent;
            themeButton.BackColor=darkTheme?Color.FromArgb(31,48,78):Color.FromArgb(210,225,245); themeButton.FlatAppearance.BorderSize=0;
            themeButton.ForeColor=darkTheme?Color.White:Color.FromArgb(20,75,145);
            themeButton.Text=darkTheme?"☀":"☾";
            foreach(Control c in Controls)
            {
                if(c==header||c==footer) continue;
                if(c==start){c.BackColor=Color.FromArgb(20,112,210);c.ForeColor=Color.White;}
                else if(c==cancel){c.BackColor=darkTheme?Color.FromArgb(91,39,52):Color.FromArgb(255,226,231);c.ForeColor=darkTheme?Color.FromArgb(255,220,225):Color.FromArgb(135,30,48);cancel.FlatAppearance.BorderColor=darkTheme?Color.FromArgb(190,75,95):Color.FromArgb(220,125,140);}
                else if(c==updateButton||c==settingsButton){c.BackColor=darkTheme?Color.FromArgb(29,39,61):Color.FromArgb(226,234,246);c.ForeColor=fg;}
                else if(c is Button){c.BackColor=darkTheme?Color.FromArgb(31,42,66):Color.White;c.ForeColor=fg;}
                else {c.BackColor=bg;c.ForeColor=fg;}
            }
            foreach(Control c in footer.Controls){c.BackColor=darkTheme?Color.FromArgb(29,39,61):Color.FromArgb(226,234,246);c.ForeColor=fg;}
            foreach(Control c in header.Controls) if(c!=logo&&c!=themeButton)c.ForeColor=fg;
            heading.ForeColor=darkTheme?Color.White:Color.FromArgb(25,39,62);
            SelectAction(selectedAction);
        }

        async System.Threading.Tasks.Task CheckForUpdatesAsync(bool manual)
        {
            try
            {
                using var client=new HttpClient(); client.DefaultRequestHeaders.UserAgent.ParseAdd("PC-Power-Timer-Pro"); client.Timeout=TimeSpan.FromSeconds(8);
                using var response=await client.GetAsync("https://api.github.com/repos/Ditbow/PC-Power-Timer/releases/latest");
                if(!response.IsSuccessStatusCode){if(manual)MessageBox.Show(lang=="RU"?"Пока нет опубликованных релизов.":"No published releases are available yet.",T("title"));return;}
                using var stream=await response.Content.ReadAsStreamAsync(); using var json=await JsonDocument.ParseAsync(stream);
                string? tag=json.RootElement.TryGetProperty("tag_name",out var te)?te.GetString():null;
                string? url=json.RootElement.TryGetProperty("html_url",out var ue)?ue.GetString():null;
                string latest=(tag??"").TrimStart('v','V');
                if(Version.TryParse(latest,out var remote)&&Version.TryParse(CurrentVersion,out var current)&&Uri.TryCreate(url,UriKind.Absolute,out var page))
                {
                    if(remote>current)
                    {
                        if(MessageBox.Show($"{T("update_available")} {tag}\n{T("update_question")}",T("title"),MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.Yes)
                            Process.Start(new ProcessStartInfo(page.ToString()){UseShellExecute=true});
                    }
                    else if(manual) MessageBox.Show(lang=="RU"?"У вас установлена последняя версия.":"You have the latest version.",T("title"),MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
            catch{if(manual)MessageBox.Show(lang=="RU"?"Не удалось связаться с GitHub. Проверьте подключение к интернету.":"Could not contact GitHub. Check your internet connection.",T("title"));}
        }
    }

}
