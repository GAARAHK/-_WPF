# ?? 端口设置修复确认

## ? 修复方案

### 1. 修改 `TcpServerService.cs`
- 移除了 `_port` 字段的 `readonly` 修饰符。
- 在 `ConnectAsync(string portName)` 方法中添加了端口解析逻辑。
- 现在 `ConnectAsync` 会优先使用传入的 `portName` 参数作为监听端口，而不是使用构造函数中设置的默认值。

```csharp
public async Task ConnectAsync(string portName)
{
    if (_isRunning) return;

    if (int.TryParse(portName, out int port))
    {
        _port = port;
    }
    else
    {
        throw new ArgumentException($"Invalid port number: {portName}");
    }

    try
    {
        _tcpListener = new TcpListener(IPAddress.Any, _port);
        // ...
    }
    // ...
}
```

### 2. 修复原理
- 之前 `TcpServerService` 忽略了 `ConnectAsync` 传入的 `portName` 参数，始终使用构造函数初始化的 `_port` (默认为 8888)。
- `MainViewModel` 虽然正确绑定了界面上的端口输入框到 `PortName` 属性，并将其传递给了 `ConnectAsync`，但由于服务层的忽略，导致设置无效。
- 现在的修改确保了服务层正确使用传入的端口号。

## ?? 预期效果
- 在界面 "监听端口" 输入框中输入任意有效端口号（如 9999）。
- 点击 "启动服务器"。
- 服务器将监听你输入的端口（9999），而不是默认的 8888。
- 状态栏和日志应该显示正确的端口号。

请运行程序验证端口设置是否生效。
