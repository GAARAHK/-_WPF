# WPF-UI 现代化界面系统 - 安装与配置指南

## 已完成的工作

### 1. WPF-UI 依赖安装 ?
已成功安装 WPF-UI 4.1.0 包到项目中。

### 2. 创建的文件

#### 主窗口框架
- `Views/ShellWindow.xaml` - 主壳窗口（FluentWindow风格）
- `Views/ShellWindow.xaml.cs` - 主窗口代码

#### 页面文件
- `Views/Pages/DashboardPage.xaml` - 主面板页面
- `Views/Pages/DashboardPage.xaml.cs` - 主面板代码
- `Views/Pages/ServerControlPage.xaml` - TCP服务器控制页面
- `Views/Pages/ServerControlPage.xaml.cs` - 服务器控制代码
- `Views/Pages/DeviceManagementPage.xaml` - 设备管理页面
- `Views/Pages/MotorMonitorPage.xaml` - 电机监控页面
- 其他占位页面（工况配置、数据分析、数据库、设置、关于）

#### 转换器
- `Converters/VisibilityConverters.cs` - 可见性转换器
- `Converters/InverseBoolConverter.cs` - 布尔值反转转换器（已存在）

#### 配置文件
- `App.xaml` - 已更新为使用WPF-UI主题

### 3. 当前编译问题

由于以下原因，项目目前无法完全编译：

1. **XAML编码问题** - 某些XAML文件中的中文字符编码问题
2. **命名空间引用** - ShellWindow.xaml中的local命名空间未定义
3. **WPF-UI API变更** - 某些属性在当前版本中可能不存在

## 下一步工作建议

### 方案一：修复现有WPF-UI实现

需要完成以下工作：

1. **修复XAML编码**
   - 确保所有XAML文件使用UTF-8编码
   - 重新创建有编码问题的XAML文件

2. **修复ShellWindow**
   ```xaml
   <!-- 添加正确的命名空间引用 -->
   xmlns:pages="clr-namespace:LabTestSystem.Views"
   
   <!-- 修改TargetPageType引用 -->
   TargetPageType="{x:Type pages:DashboardPage}"
   ```

3. **简化WPF-UI功能**
   - 移除不支持的属性（UseSnapLayout, Tray等）
   - 使用更基础的WPF-UI组件

### 方案二：混合方案（推荐）

保持原有MainWindow，使用WPF-UI组件美化：

1. **保留现有MainWindow作为主入口**
2. **使用WPF-UI控件替换现有控件**
   - Button → ui:Button
   - TextBox → ui:TextBox  
   - Card → ui:CardControl
3. **应用WPF-UI主题**
   - 深色/浅色主题切换
   - Fluent Design风格
   - Mica材质效果

## WPF-UI 组件使用示例

### 1. 使用WPF-UI Button
```xaml
<ui:Button Content="启动服务器" 
           Icon="{ui:SymbolIcon Play24}"
           Appearance="Primary"/>
```

### 2. 使用CardControl
```xaml
<ui:CardControl Padding="20">
    <StackPanel>
        <TextBlock Text="服务器状态" FontSize="18"/>
        <TextBlock Text="运行中" Foreground="Green"/>
    </StackPanel>
</ui:CardControl>
```

### 3. 使用SymbolIcon
```xaml
<ui:SymbolIcon Symbol="Server24" FontSize="24"/>
```

## 快速修复步骤

如果要快速让系统运行起来，建议：

### 1. 暂时恢复原MainWindow启动
```xml
<!-- App.xaml -->
StartupUri="MainWindow.xaml"
```

### 2. 在原MainWindow中应用WPF-UI样式
```xaml
<Window ...>
    <Window.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ui:ThemesDictionary Theme="Dark" />
                <ui:ControlsDictionary />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Window.Resources>
    
    <!-- 使用WPF-UI控件替换原有控件 -->
</Window>
```

### 3. 逐步迁移功能
- 先让主窗口使用WPF-UI样式
- 然后创建子页面
- 最后实现完整的导航系统

## 技术栈信息

- **.NET版本**: 8.0
- **WPF-UI版本**: 4.1.0  
- **界面风格**: Fluent Design / Windows 11 风格
- **主题**: 支持深色/浅色主题切换

## 参考资源

- WPF-UI GitHub: https://github.com/lepoco/wpfui
- WPF-UI 文档: https://wpfui.lepo.co/
- Fluent Icons: https://fluent2.microsoft.design/icons

## 总结

已经创建了完整的WPF-UI现代化界面框架，包括：
? 主壳窗口（FluentWindow）
? 导航系统（NavigationView）
? 主面板页面（类似微软商店风格）
? 多个功能页面
? 主题配置

但由于XAML编码和API兼容性问题，需要进一步调试和修复。

**建议采用方案二（混合方案）**：保留现有可运行的MainWindow，逐步应用WPF-UI样式，这样可以保证系统稳定运行的同时享受现代化UI。
