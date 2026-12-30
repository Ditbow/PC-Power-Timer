using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;

internal static class Program
{
    static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PCPowerTimer");
    static readonly string StatePath = Path.Combine(Root, "timer.json");
    static readonly string[] Langs = { "RU", "EN", "ES", "ZH", "JA" };
    static string lang = "RU";

    [STAThread]
    static void Main(string[] args)
    {
        Directory.CreateDirectory(Root);
        if (args.Length > 0 && args[0] == "--worker")
        {
            if (args.Length >= 4) Worker(long.Parse(args[1]), args[2], args[3]);
            return;
        }
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    static string T(string key) => Texts[lang].TryGetValue(key, out var value) ? value : key;

    static readonly System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string,string>> Texts = new()
    {
      ["RU"] = new() { ["title"]="PC Power Timer Pro",["language"]="Язык",["action"]="Действие",["shutdown"]="Выключение",["restart"]="Перезагрузка",["sleep"]="Сон",["bios"]="BIOS / UEFI",["duration"]="Через",["hours"]="Часы",["minutes"]="Минуты",["start"]="Запустить таймер",["cancel"]="Отменить",["ready"]="Готово к работе",["active"]="Таймер активен",["cancelled"]="Таймер отменён",["started"]="Таймер запущен",["invalid"]="Укажите время больше нуля.",["warning"]="Сохраните открытые документы перед выполнением действия.",["five"]="До выполнения осталось 5 минут.",["one"]="До выполнения осталась 1 минута.",["done"]="Время вышло. Выполняется действие."] },
      ["EN"] = new() { ["title"]="PC Power Timer Pro",["language"]="Language",["action"]="Action",["shutdown"]="Shut down",["restart"]="Restart",["sleep"]="Sleep",["bios"]="BIOS / UEFI",["duration"]="In",["hours"]="Hours",["minutes"]="Minutes",["start"]="Start timer",["cancel"]="Cancel",["ready"]="Ready",["active"]="Timer is active",["cancelled"]="Timer cancelled",["started"]="Timer started",["invalid"]="Enter a duration greater than zero.",["warning"]="Save your open work before the action runs.",["five"]="5 minutes remaining.",["one"]="1 minute remaining.",["done"]="Time is up. Executing action."] },
      ["ES"] = new() { ["title"]="PC Power Timer Pro",["language"]="Idioma",["action"]="Acción",["shutdown"]="Apagar",["restart"]="Reiniciar",["sleep"]="Suspender",["bios"]="BIOS / UEFI",["duration"]="Dentro de",["hours"]="Horas",["minutes"]="Minutos",["start"]="Iniciar temporizador",["cancel"]="Cancelar",["ready"]="Listo",["active"]="Temporizador activo",["cancelled"]="Temporizador cancelado",["started"]="Temporizador iniciado",["invalid"]="Indique una duración mayor que cero.",["warning"]="Guarde su trabajo antes de ejecutar la acción.",["five"]="Quedan 5 minutos.",["one"]="Queda 1 minuto.",["done"]="Tiempo agotado. Ejecutando acción."] },
      ["ZH"] = new() { ["title"]="PC Power Timer Pro",["language"]="语言",["action"]="操作",["shutdown"]="关机",["restart"]="重启",["sleep"]="睡眠",["bios"]="BIOS / UEFI",["duration"]="倒计时",["hours"]="小时",["minutes"]="分钟",["start"]="启动定时器",["cancel"]="取消",["ready"]="就绪",["active"]="定时器运行中",["cancelled"]="定时器已取消",["started"]="定时器已启动",["invalid"]="请输入大于零的时间。",["warning"]="执行操作前请保存所有文件。",["five"]="还剩 5 分钟。",["one"]="还剩 1 分钟。",["done"]="时间到，正在执行操作。"] },
      ["JA"] = new() { ["title"]="PC Power Timer Pro",["language"]="言語",["action"]="動作",["shutdown"]="シャットダウン",["restart"]="再起動",["sleep"]="スリープ",["bios"]="BIOS / UEFI",["duration"]="実行まで",["hours"]="時間",["minutes"]="分",["start"]="タイマー開始",["cancel"]="キャンセル",["ready"]="準備完了",["active"]="タイマー動作中",["cancelled"]="タイマーを解除しました",["started"]="タイマーを開始しました",["invalid"]="0 より大きい時間を入力してください。",["warning"]="実行前に作業中のファイルを保存してください。",["five"]="残り 5 分です。",["one"]="残り 1 分です。",["done"]="時間になりました。動作を実行します。"] }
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
        lang = Langs.Contains(language) ? language : "RU";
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
                case "bios": Process.Start(new ProcessStartInfo("shutdown.exe","/r /fw /t 0") { CreateNoWindow=true, UseShellExecute=false, Verb="runas" }); break;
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
        Button start = new(), cancel = new();
        System.Windows.Forms.Timer clock = new();

        public MainForm()
        {
            Text=T("title"); ClientSize=new Size(440,330); MinimumSize=new Size(440,330); StartPosition=FormStartPosition.CenterScreen;
            Font=new Font("Segoe UI",10); BackColor=Color.FromArgb(245,247,250);
            var heading=new Label { Text="PC Power Timer Pro", Font=new Font("Segoe UI Semibold",18), AutoSize=true, Location=new Point(24,18) }; Controls.Add(heading);
            languageLabel=AddLabel(T("language"),24,70); language.SetBounds(160,66,245,30); language.DropDownStyle=ComboBoxStyle.DropDownList; language.Items.AddRange(new object[]{"Русский","English","Español","简体中文","日本語"}); language.SelectedIndex=0; language.SelectedIndexChanged += (_,_)=>{lang=Langs[language.SelectedIndex]; RefreshText();}; Controls.Add(language);
            actionLabel=AddLabel(T("action"),24,115); action.SetBounds(160,111,245,30); action.DropDownStyle=ComboBoxStyle.DropDownList; Controls.Add(action);
            durationLabel=AddLabel(T("duration"),24,160); hoursLabel=new Label { Location=new Point(160,188), AutoSize=true }; minutesLabel=new Label { Location=new Point(245,188), AutoSize=true }; Controls.Add(hoursLabel); Controls.Add(minutesLabel); hours.SetBounds(160,156,75,30); hours.Maximum=999; minutes.SetBounds(245,156,75,30); minutes.Maximum=59; Controls.Add(hours); Controls.Add(minutes);
            status.SetBounds(24,202,390,24); status.AutoSize=false; Controls.Add(status);
            remaining.SetBounds(24,229,390,24); Controls.Add(remaining);
            start.SetBounds(24,265,185,40); start.BackColor=Color.FromArgb(35,105,190); start.ForeColor=Color.White; start.FlatStyle=FlatStyle.Flat; start.Click+=StartTimer; Controls.Add(start);
            cancel.SetBounds(224,265,185,40); cancel.Click+=CancelTimer; Controls.Add(cancel);
            clock.Interval=1000; clock.Tick+=(_,_)=>UpdateState(); clock.Start();
            RefreshText(); UpdateState();
        }
        Label AddLabel(string s,int x,int y) { var l=new Label { Text=s, Location=new Point(x,y+4), AutoSize=true }; Controls.Add(l); return l; }
        void RefreshText()
        {
            Text=T("title"); action.Items.Clear(); action.Items.AddRange(new object[]{T("shutdown"),T("restart"),T("sleep"),T("bios")}); if(action.SelectedIndex<0) action.SelectedIndex=0;
            start.Text=T("start"); cancel.Text=T("cancel"); status.Text=T("ready");
            // Refresh visible labels without rebuilding the form.
            foreach(Control c in Controls) if(c is Label l && l.Location.X==24 && l.Location.Y==74) l.Text=T("language");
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
    }
}