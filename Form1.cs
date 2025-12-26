using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace DesktopClock
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer? clockTimer;
        private Label? timeLabel;
        private bool isDragging = false;
        private Point dragStartPoint;
        private ContextMenuStrip? contextMenu;
        private bool autoStartEnabled = false;

        public Form1()
        {
            InitializeComponent();
            InitializeClock();
            InitializeContextMenu();
            LoadSettings();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // 窗体属性设置
            this.Text = "桌面时钟";
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Black;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new Size(200, 80);

            // 设置窗口透明度（不使用TransparencyKey，避免鼠标事件穿透）
            this.Opacity = 0.9;
            this.BackColor = Color.FromArgb(32, 32, 32); // 深灰色背景

            this.ResumeLayout(false);
        }

        private void InitializeClock()
        {
            // 创建时间显示标签
            timeLabel = new Label();
            timeLabel.Text = DateTime.Now.ToString("HH:mm:ss");
            timeLabel.Font = new Font("Consolas", 24, FontStyle.Bold);
            timeLabel.ForeColor = Color.Lime;
            timeLabel.BackColor = Color.FromArgb(32, 32, 32); // 与背景相同颜色
            timeLabel.AutoSize = true;
            timeLabel.Location = new Point(20, 20);
            this.Controls.Add(timeLabel);

            // 创建定时器
            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 1000; // 每秒更新一次
            clockTimer.Tick += ClockTimer_Tick;
            clockTimer.Start();

            // 初始化窗口位置到右上角
            Rectangle screenBounds = Screen.PrimaryScreen!.WorkingArea;
            this.Location = new Point(screenBounds.Right - this.Width - 20, 20);
        }

        private void InitializeContextMenu()
        {
            contextMenu = new ContextMenuStrip();
            
            // 置顶选项
            ToolStripMenuItem topMostItem = new ToolStripMenuItem("总是置顶");
            topMostItem.Checked = true;
            topMostItem.Click += (s, e) => 
            {
                this.TopMost = !this.TopMost;
                topMostItem.Checked = this.TopMost;
            };
            
            // 开机自启动选项
            ToolStripMenuItem autoStartItem = new ToolStripMenuItem("开机自启动");
            autoStartItem.Click += (s, e) => 
            {
                ToggleAutoStart();
                autoStartItem.Checked = autoStartEnabled;
            };
            
            // 退出选项
            ToolStripMenuItem exitItem = new ToolStripMenuItem("退出");
            exitItem.Click += (s, e) => Application.Exit();
            
            if (contextMenu != null)
            {
                contextMenu.Items.AddRange(new ToolStripItem[] { topMostItem, autoStartItem, new ToolStripSeparator(), exitItem });
                this.ContextMenuStrip = contextMenu;
            }
            
            // 检查当前自启动状态
            autoStartEnabled = IsAutoStartEnabled();
            autoStartItem.Checked = autoStartEnabled;
        }

        private void ClockTimer_Tick(object? sender, EventArgs e)
        {
            if (timeLabel != null)
                timeLabel.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void LoadSettings()
        {
            // 这里可以从注册表或配置文件加载设置
            // 目前使用默认设置
        }

        private void SaveSettings()
        {
            // 保存设置到注册表或配置文件
        }

        private void ToggleAutoStart()
        {
            string appName = "DesktopClock";
            string appPath = Application.ExecutablePath;

            try
            {
                RegistryKey? registryKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
                
                if (registryKey != null)
                {
                    if (autoStartEnabled)
                    {
                        registryKey.DeleteValue(appName, false);
                        autoStartEnabled = false;
                    }
                    else
                    {
                        registryKey.SetValue(appName, appPath);
                        autoStartEnabled = true;
                    }
                    registryKey.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"设置开机自启动失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsAutoStartEnabled()
        {
            string appName = "DesktopClock";
            
            try
            {
                RegistryKey? registryKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false);
                
                if (registryKey != null)
                {
                    object? value = registryKey.GetValue(appName);
                    registryKey.Close();
                    return value != null;
                }
            }
            catch (Exception)
            {
                return false;
            }
            
            return false;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragStartPoint = new Point(e.X, e.Y);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            
            if (isDragging)
            {
                Point currentScreenPos = this.PointToScreen(new Point(e.X, e.Y));
                this.Location = new Point(
                    currentScreenPos.X - dragStartPoint.X,
                    currentScreenPos.Y - dragStartPoint.Y
                );
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            isDragging = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveSettings();
            base.OnFormClosing(e);
        }
    }
}