# 桌面时钟应用程序

一个简洁的Windows桌面时钟程序，可以实时显示时分秒，支持开机自启动。

## 功能特点

- 实时显示当前时间（时分秒）
- 简洁的界面设计，绿色LED风格显示
- 可拖拽移动位置
- 窗口置顶功能
- 开机自启动选项
- 右键菜单设置

## 编译和运行

### 方法1：使用Visual Studio
1. 安装Visual Studio 2022（包含.NET桌面开发工作负载）
2. 打开 `DesktopClock.sln` 解决方案文件
3. 按 F5 或点击"启动"按钮运行
4. 或者在Release模式下编译生成exe文件

### 方法2：使用.NET CLI（需要安装.NET 8.0 SDK）
```bash
# 编译项目
dotnet build

# 运行程序
dotnet run

# 发布为单文件exe
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

### 方法3：使用csc.exe（如果已安装.NET Framework）
```bash
# 进入项目目录
cd d:\code

# 手动编译
csc /target:winexe /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /out:DesktopClock.exe Form1.cs Program.cs
```

## 使用说明

1. **移动位置**：左键点击并拖拽时钟窗口到任意位置
2. **设置菜单**：右键点击时钟窗口打开菜单
   - **总是置顶**：保持时钟窗口在其他窗口之上
   - **开机自启动**：设置程序随Windows系统启动
   - **退出**：关闭程序

3. **默认位置**：程序启动时默认位于屏幕右上角

## 技术特性

- 使用 .NET 8.0 Windows Forms
- 半透明背景（90%不透明度）
- 黑色背景配绿色LED字体
- 每秒自动更新时间
- 支持Windows 10/11

## 文件说明

- `Form1.cs` - 主窗体代码
- `Program.cs` - 程序入口点
- `DesktopClock.csproj` - 项目配置文件
- `DesktopClock.sln` - Visual Studio解决方案文件

## 故障排除

如果无法编译，请确保：
1. 已安装.NET 8.0 SDK或Visual Studio 2022
2. 在Windows环境下运行
3. 项目文件路径没有中文字符

## 自定义

您可以修改以下内容来自定义时钟：
- 字体大小和颜色：在 `Form1.cs` 的 `InitializeClock` 方法中
- 窗口透明度：在 `InitializeComponent` 方法中修改 `Opacity` 值
- 时间格式：在 `ClockTimer_Tick` 方法中修改格式字符串