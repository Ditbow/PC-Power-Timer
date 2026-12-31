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
    const string CurrentVersion = "1.1.1";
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
      ["RU"] = new() { ["title"]="PC Power Timer Pro",["language"]="Язык",["action"]="Действие",["shutdown"]="Выключение",["restart"]="Перезагрузка",["sleep"]="Сон",["bios"]="BIOS / UEFI",["duration"]="Через",["hours"]="Часы",["minutes"]="Минуты",["start"]="Запустить таймер",["cancel"]="Отменить",["ready"]="Готово к работе",["active"]="Таймер активен",["cancelled"]="Таймер отменён",["started"]="Таймер запущен",["invalid"]="Укажите время больше нуля.",["warning"]="Сохраните открытые документы перед выполнением действия.",["five"]="До выполнения осталось 5 минут.",["one"]="До выполнения осталась 1 минута.",["done"]="Время вышло. Выполняется действие.",["update_available"]="Доступно обновление. Новая версия:",["update_question"]="Открыть страницу загрузки?" },
      ["EN"] = new() { ["title"]="PC Power Timer Pro",["language"]="Language",["action"]="Action",["shutdown"]="Shut down",["restart"]="Restart",["sleep"]="Sleep",["bios"]="BIOS / UEFI",["duration"]="In",["hours"]="Hours",["minutes"]="Minutes",["start"]="Start timer",["cancel"]="Cancel",["ready"]="Ready",["active"]="Timer is active",["cancelled"]="Timer cancelled",["started"]="Timer started",["invalid"]="Enter a duration greater than zero.",["warning"]="Save your open work before the action runs.",["five"]="5 minutes remaining.",["one"]="1 minute remaining.",["done"]="Time is up. Executing action.",["update_available"]="An update is available. Latest version:",["update_question"]="Open the download page?" },
      ["ES"] = new() { ["title"]="PC Power Timer Pro",["language"]="Idioma",["action"]="Acción",["shutdown"]="Apagar",["restart"]="Reiniciar",["sleep"]="Suspender",["bios"]="BIOS / UEFI",["duration"]="Dentro de",["hours"]="Horas",["minutes"]="Minutos",["start"]="Iniciar temporizador",["cancel"]="Cancelar",["ready"]="Listo",["active"]="Temporizador activo",["cancelled"]="Temporizador cancelado",["started"]="Temporizador iniciado",["invalid"]="Indique una duración mayor que cero.",["warning"]="Guarde su trabajo antes de ejecutar la acción.",["five"]="Quedan 5 minutos.",["one"]="Queda 1 minuto.",["done"]="Tiempo agotado. Ejecutando acción.",["update_available"]="Hay una actualización disponible. Nueva versión:",["update_question"]="¿Abrir la página de descarga?" },
      ["ZH"] = new() { ["title"]="PC Power Timer Pro",["language"]="语言",["action"]="操作",["shutdown"]="关机",["restart"]="重启",["sleep"]="睡眠",["bios"]="BIOS / UEFI",["duration"]="倒计时",["hours"]="小时",["minutes"]="分钟",["start"]="启动定时器",["cancel"]="取消",["ready"]="就绪",["active"]="定时器运行中",["cancelled"]="定时器已取消",["started"]="定时器已启动",["invalid"]="请输入大于零的时间。",["warning"]="执行操作前请保存所有文件。",["five"]="还剩 5 分钟。",["one"]="还剩 1 分钟。",["done"]="时间到，正在执行操作。",["update_available"]="有可用更新。最新版本：",["update_question"]="打开下载页面吗？" },
      ["JA"] = new() { ["title"]="PC Power Timer Pro",["language"]="言語",["action"]="動作",["shutdown"]="シャットダウン",["restart"]="再起動",["sleep"]="スリープ",["bios"]="BIOS / UEFI",["duration"]="実行まで",["hours"]="時間",["minutes"]="分",["start"]="タイマー開始",["cancel"]="キャンセル",["ready"]="準備完了",["active"]="タイマー動作中",["cancelled"]="タイマーを解除しました",["started"]="タイマーを開始しました",["invalid"]="0 より大きい時間を入力してください。",["warning"]="実行前に作業中のファイルを保存してください。",["five"]="残り 5 分です。",["one"]="残り 1 分です。",["done"]="時間になりました。動作を実行します。",["update_available"]="アップデートがあります。最新バージョン：",["update_question"]="ダウンロードページを開きますか？" },
      ["DE"] = new() { ["title"]="PC Power Timer Pro",["language"]="Sprache",["action"]="Aktion",["shutdown"]="Herunterfahren",["restart"]="Neustart",["sleep"]="Energie sparen",["bios"]="BIOS / UEFI",["duration"]="In",["hours"]="Stunden",["minutes"]="Minuten",["start"]="Timer starten",["cancel"]="Abbrechen",["ready"]="Bereit",["active"]="Timer läuft",["cancelled"]="Timer abgebrochen",["started"]="Timer gestartet",["invalid"]="Bitte eine Dauer größer als null eingeben.",["warning"]="Bitte speichern Sie Ihre offenen Dateien vor der Aktion.",["five"]="Noch 5 Minuten.",["one"]="Noch 1 Minute.",["done"]="Zeit abgelaufen. Aktion wird ausgeführt.",["update_available"]="Ein Update ist verfügbar. Neue Version:",["update_question"]="Downloadseite öffnen?" },
      ["FR"] = new() { ["title"]="PC Power Timer Pro",["language"]="Langue",["action"]="Action",["shutdown"]="Éteindre",["restart"]="Redémarrer",["sleep"]="Veille",["bios"]="BIOS / UEFI",["duration"]="Dans",["hours"]="Heures",["minutes"]="Minutes",["start"]="Démarrer le minuteur",["cancel"]="Annuler",["ready"]="Prêt",["active"]="Minuteur actif",["cancelled"]="Minuteur annulé",["started"]="Minuteur démarré",["invalid"]="Saisissez une durée supérieure à zéro.",["warning"]="Enregistrez vos documents avant l’exécution de l’action.",["five"]="Il reste 5 minutes.",["one"]="Il reste 1 minute.",["done"]="Le temps est écoulé. Exécution de l’action.",["update_available"]="Une mise à jour est disponible. Nouvelle version :",["update_question"]="Ouvrir la page de téléchargement ?" },
      ["PT"] = new() { ["title"]="PC Power Timer Pro",["language"]="Idioma",["action"]="Ação",["shutdown"]="Desligar",["restart"]="Reiniciar",["sleep"]="Suspender",["bios"]="BIOS / UEFI",["duration"]="Em",["hours"]="Horas",["minutes"]="Minutos",["start"]="Iniciar temporizador",["cancel"]="Cancelar",["ready"]="Pronto",["active"]="Temporizador ativo",["cancelled"]="Temporizador cancelado",["started"]="Temporizador iniciado",["invalid"]="Introduza uma duração superior a zero.",["warning"]="Guarde os seus documentos antes da execução da ação.",["five"]="Faltam 5 minutos.",["one"]="Falta 1 minuto.",["done"]="O tempo terminou. A executar a ação.",["update_available"]="Está disponível uma atualização. Nova versão:",["update_question"]="Abrir a página de transferência?" },
      ["IT"] = new() { ["title"]="PC Power Timer Pro",["language"]="Lingua",["action"]="Azione",["shutdown"]="Arresta",["restart"]="Riavvia",["sleep"]="Sospensione",["bios"]="BIOS / UEFI",["duration"]="Tra",["hours"]="Ore",["minutes"]="Minuti",["start"]="Avvia timer",["cancel"]="Annulla",["ready"]="Pronto",["active"]="Timer attivo",["cancelled"]="Timer annullato",["started"]="Timer avviato",["invalid"]="Inserisci una durata maggiore di zero.",["warning"]="Salva i documenti aperti prima di eseguire l'azione.",["five"]="Mancano 5 minuti.",["one"]="Manca 1 minuto.",["done"]="Tempo scaduto. Esecuzione dell'azione.",["update_available"]="È disponibile un aggiornamento. Nuova versione:",["update_question"]="Aprire la pagina di download?" }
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
        ComboBox language = new(), action = new();
        NumericUpDown hours = new(), minutes = new();
        Label status = new(), remaining = new();
        Label languageLabel = new(), actionLabel = new(), durationLabel = new(), hoursLabel = new(), minutesLabel = new();
        Button start = new(), cancel = new(), themeButton = new();
        bool darkTheme = true;
        System.Windows.Forms.Timer clock = new();

        public MainForm()
        {
            Text=T("title"); Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath)!; darkTheme = LoadTheme(); ClientSize=new Size(440,370); MinimumSize=new Size(440,370); MaximumSize=new Size(440,370); FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false; StartPosition=FormStartPosition.CenterScreen;
            AutoScaleMode=AutoScaleMode.Dpi; Font=new Font("Segoe UI",10); BackColor=Color.FromArgb(30,33,39); ForeColor=Color.FromArgb(235,238,242);
            var heading=new Label { Text="PC Power Timer Pro", Font=new Font("Segoe UI Semibold",18), AutoSize=true, Location=new Point(24,18) }; Controls.Add(heading);
            themeButton.SetBounds(374,16,42,36); themeButton.Font=new Font("Segoe UI Symbol",14); themeButton.TextAlign=ContentAlignment.MiddleCenter; themeButton.Padding=new Padding(0,0,0,4); themeButton.FlatStyle=FlatStyle.Flat; themeButton.Click+=(_,_)=>{darkTheme=!darkTheme;SaveTheme();ApplyTheme();}; Controls.Add(themeButton);
            languageLabel=AddLabel(T("language"),24,70); language.SetBounds(160,66,245,30); language.DropDownStyle=ComboBoxStyle.DropDownList; language.BackColor=Color.FromArgb(43,47,55); language.ForeColor=Color.White; language.Items.AddRange(LanguageNames.Cast<object>().ToArray()); language.SelectedIndex=Array.IndexOf(Langs,lang); language.SelectedIndexChanged += (_,_)=>{if(language.SelectedIndex>=0){lang=Langs[language.SelectedIndex]; SaveLanguage(); RefreshText();}}; Controls.Add(language);
            actionLabel=AddLabel(T("action"),24,115); action.SetBounds(160,111,245,30); action.DropDownStyle=ComboBoxStyle.DropDownList; action.BackColor=Color.FromArgb(43,47,55); action.ForeColor=Color.White; Controls.Add(action);
            durationLabel=AddLabel(T("duration"),24,160); hoursLabel=new Label { Location=new Point(160,188), AutoSize=true }; minutesLabel=new Label { Location=new Point(245,188), AutoSize=true }; Controls.Add(hoursLabel); Controls.Add(minutesLabel); hours.SetBounds(160,156,75,30); hours.Maximum=999; hours.BackColor=Color.FromArgb(43,47,55); hours.ForeColor=Color.White; minutes.SetBounds(245,156,75,30); minutes.Maximum=59; minutes.BackColor=Color.FromArgb(43,47,55); minutes.ForeColor=Color.White; Controls.Add(hours); Controls.Add(minutes);
            status.SetBounds(24,202,390,24); status.AutoSize=false; Controls.Add(status);
            remaining.SetBounds(24,229,390,24); Controls.Add(remaining);
            start.SetBounds(24,265,185,40); start.BackColor=Color.FromArgb(35,105,190); start.ForeColor=Color.White; start.FlatStyle=FlatStyle.Flat; start.Click+=StartTimer; Controls.Add(start);
            cancel.SetBounds(224,265,185,40); cancel.Click+=CancelTimer; cancel.BackColor=Color.FromArgb(43,47,55); cancel.ForeColor=Color.White; cancel.FlatStyle=FlatStyle.Flat; Controls.Add(cancel);
            clock.Interval=1000; clock.Tick+=(_,_)=>UpdateState(); clock.Start();
            Shown += async (_,_) => await CheckForUpdatesAsync();
            RefreshText(); ApplyTheme(); UpdateState();
        }
        Label AddLabel(string s,int x,int y) { var l=new Label { Text=s, Location=new Point(x,y+4), AutoSize=true }; Controls.Add(l); return l; }
        void RefreshText()
        {
            Text=T("title"); action.Items.Clear(); action.Items.AddRange(new object[]{T("shutdown"),T("restart"),T("sleep"),T("bios")}); if(action.SelectedIndex<0) action.SelectedIndex=0;
            start.Text=T("start"); cancel.Text=T("cancel"); status.Text=T("ready");
            languageLabel.Text=T("language"); actionLabel.Text=T("action"); durationLabel.Text=T("duration"); hoursLabel.Text=T("hours"); minutesLabel.Text=T("minutes");
        }
        void StartTimer(object? sender, EventArgs e)
        {
            long seconds=(long)hours.Value*3600+(long)minutes.Value*60;
            if(seconds<=0){MessageBox.Show(T("invalid"),T("title"),MessageBoxButtons.OK,MessageBoxIcon.Warning);return;}
            if(ReadState()!=null){MessageBox.Show(T("active"),T("title"));return;}
            MessageBox.Show(T("warning"),T("title"),MessageBoxButtons.OK,MessageBoxIcon.Information);
            string[] actions={"shutdown","restart","sleep","bios"}; long end=DateTimeOffset.UtcNow.ToUnixTimeSeconds()+seconds;
            string exe=Application.ExecutablePath;
            var p=Process.Start(new ProcessStartInfo(exe,$"--worker {end} {actions[Math.Max(0,action.SelectedIndex)]} {lang}"){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden});
            if(p!=null){File.WriteAllText(StatePath,JsonSerializer.Serialize(new TimerState{Pid=p.Id,End=end,Action=actions[Math.Max(0,action.SelectedIndex)]})); status.Text=T("started"); UpdateState();}
        }
        void CancelTimer(object? sender, EventArgs e)
        {
            var s=ReadState(); if(s==null){status.Text=T("ready");return;}
            try{Process.GetProcessById(s.Pid).Kill(true);}catch{}
            try{File.Delete(StatePath);}catch{}
            status.Text=T("cancelled"); remaining.Text="";
        }
        void UpdateState()
        {
            var s=ReadState(); if(s==null){remaining.Text="";cancel.Enabled=false;return;}
            cancel.Enabled=true; long left=Math.Max(0,s.End-DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            remaining.Text=$"{T("active")}: {TimeSpan.FromSeconds(left):hh\\:mm\\:ss}";
        }

        bool LoadTheme()
        {
            try { return !File.Exists(ThemePath) || File.ReadAllText(ThemePath).Trim().Equals("dark",StringComparison.OrdinalIgnoreCase); }
            catch { return true; }
        }
        void SaveTheme()
        {
            try { File.WriteAllText(ThemePath,darkTheme ? "dark" : "light"); } catch {}
        }
        void ApplyTheme()
        {
            Color bg=darkTheme ? Color.FromArgb(30,33,39) : Color.FromArgb(246,247,249);
            Color fg=darkTheme ? Color.FromArgb(235,238,242) : Color.FromArgb(35,38,43);
            Color field=darkTheme ? Color.FromArgb(43,47,55) : Color.White;
            BackColor=bg; ForeColor=fg;
            foreach(Control control in Controls)
            {
                if(control==start) { start.BackColor=Color.FromArgb(35,105,190); start.ForeColor=Color.White; continue; }
                if(control==cancel || control==themeButton) { control.BackColor=darkTheme ? Color.FromArgb(43,47,55) : Color.FromArgb(230,233,237); control.ForeColor=fg; continue; }
                if(control is ComboBox || control is NumericUpDown) { control.BackColor=field; control.ForeColor=fg; continue; }
                control.BackColor=bg; control.ForeColor=fg;
            }
            themeButton.Text=darkTheme ? "☀" : "☾";
            themeButton.AccessibleName=darkTheme ? "Switch to light theme" : "Switch to dark theme";
            themeButton.FlatAppearance.BorderSize=0;
        }
        async System.Threading.Tasks.Task CheckForUpdatesAsync()
        {
            try
            {
                using var client=new HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("PC-Power-Timer-Pro");
                client.Timeout=TimeSpan.FromSeconds(8);
                using var response=await client.GetAsync("https://api.github.com/repos/Ditbow/PC-Power-Timer/releases/latest");
                if(!response.IsSuccessStatusCode) return;
                using var stream=await response.Content.ReadAsStreamAsync();
                using var json=await JsonDocument.ParseAsync(stream);
                string? tag=json.RootElement.TryGetProperty("tag_name",out var tagElement) ? tagElement.GetString() : null;
                string? url=json.RootElement.TryGetProperty("html_url",out var urlElement) ? urlElement.GetString() : null;
                string latest=(tag ?? "").TrimStart('v','V');
                if(Version.TryParse(latest,out var remote) && Version.TryParse(CurrentVersion,out var current) && remote>current && Uri.TryCreate(url,UriKind.Absolute,out var page))
                {
                    if(MessageBox.Show($"{T("update_available")} {tag}\n{T("update_question")}",T("title"),MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.Yes)
                        Process.Start(new ProcessStartInfo(page.ToString()){UseShellExecute=true});
                }
            }
            catch { /* Update checks must never prevent the timer from opening. */ }
        }
    }
}
