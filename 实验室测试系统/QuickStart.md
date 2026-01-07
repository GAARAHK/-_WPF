# 快速开始指南

## 1. 系统要求

- Windows 10/11
- .NET 8.0 Runtime
- SQL Server 2016 或更高版本（可选）
- 网络环境支持TCP/IP通信

## 2. 快速启动

### 步骤1：启动TCP服务器

1. 打开应用程序
2. 在"TCP Port"输入框中输入端口号（默认：8888）
3. 点击"Start Server"按钮
4. 看到绿色指示灯亮起，状态显示"TCP Server Running"

### 步骤2：连接数据库（可选但推荐）

1. 点击"Database"按钮
2. 输入SQL Server连接信息：
   ```
   Server IP: localhost (或实际服务器IP)
   Database Name: MotorTestDB
   Username: sa (或其他有权限的用户)
   Password: ******
   ```
3. 点击"Test Connection"测试连接
4. 连接成功后点击"Connect"
5. 系统自动创建数据库表

### 步骤3：连接测试设备

客户端设备需要通过TCP连接到服务器：

**服务器地址**：您的电脑IP地址
**端口**：8888（或您设置的端口）

**示例代码（Python客户端）：**
```python
import socket
import time

# 连接到服务器
client = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
client.connect(('192.168.1.100', 8888))  # 替换为实际服务器IP

# 接收查询设备ID命令
data = client.recv(1024)
print(f"收到命令: {data.decode()}")

# 发送设备ID
device_id = "DEVICE001"
client.send(f"DEVID:{device_id}\r\n".encode())

# 发送模拟状态数据
while True:
    status1 = f"STATUS:1,1500.5,2.3,35.2,Running\r\n"
    status2 = f"STATUS:2,1480.2,2.1,33.8,Running\r\n"
    client.send(status1.encode())
    client.send(status2.encode())
    time.sleep(1)
```

**示例代码（C#客户端）：**
```csharp
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static void Main()
    {
        // 连接到服务器
        var client = new TcpClient("192.168.1.100", 8888);
        var stream = client.GetStream();
        
        // 接收查询设备ID命令
        var buffer = new byte[1024];
        var bytesRead = stream.Read(buffer, 0, buffer.Length);
        Console.WriteLine($"收到命令: {Encoding.UTF8.GetString(buffer, 0, bytesRead)}");
        
        // 发送设备ID
        var deviceId = "DEVICE001";
        var idData = Encoding.UTF8.GetBytes($"DEVID:{deviceId}\r\n");
        stream.Write(idData, 0, idData.Length);
        
        // 发送模拟状态数据
        while (true)
        {
            var status1 = $"STATUS:1,1500.5,2.3,35.2,Running\r\n";
            var status2 = $"STATUS:2,1480.2,2.1,33.8,Running\r\n";
            
            stream.Write(Encoding.UTF8.GetBytes(status1));
            stream.Write(Encoding.UTF8.GetBytes(status2));
            
            Thread.Sleep(1000);
        }
    }
}
```

### 步骤4：管理设备

1. 点击"Manage Devices"按钮
2. 查看所有已连接的设备
3. 为新设备设置Device ID：
   - 选择设备
   - 输入Device ID（如：DEVICE001）
   - 点击"Set ID"

### 步骤5：配置测试工况

1. 点击"Work Conditions"按钮
2. 选择预设工况或创建新工况
3. 调整参数：
   - 时序参数（延迟、运行时间、间隔）
   - 主电机参数（转速、PID）
   - 负载电机PWM
4. 点击"Save"保存配置
5. 点击"Broadcast to All"应用到所有设备

### 步骤6：运行测试

在主界面可以看到两个电机对（Pair 1和Pair 2）：

**方法1：直接启动**
- 点击每个电机对的"Start"按钮开始测试
- 观察实时数据（速度、电流、温度）
- 点击"Stop"停止测试

**方法2：使用工况配置**
- 在"Work Conditions"中选择工况
- 点击"Broadcast to All"
- 所有设备自动开始测试

## 3. 数据通信协议

### 客户端 → 服务器

**设备ID响应**
```
DEVID:DEVICE001\r\n
```

**状态数据上报**
```
STATUS:<MotorId>,<Speed>,<Current>,<Temperature>,<State>\r\n
```

示例：
```
STATUS:1,1500.5,2.3,35.2,Running
STATUS:2,1480.2,2.1,33.8,Running
STATUS:3,0,0,25.0,Stopped
STATUS:4,0,0,25.0,Stopped
```

参数说明：
- MotorId: 电机编号（1-4）
- Speed: 当前转速（RPM）
- Current: 当前电流（A）
- Temperature: 温度（℃）
- State: 状态（Running/Stopped/Forward/Reverse）

### 服务器 → 客户端

**查询设备ID**
```
AT+MotorGetDevID\r\n
```

**设置设备ID**
```
AT+MotorSetDevID=DEVICE001\r\n
```

**启动循环测试**
```
AT+MotorRunCycle=<MainMotorId>,<TargetSpeed>,<ForwardRunTime>,<StopIntervalTime>,<LoadMotorId>,<ForwardLoadPWM>,<ReverseLoadPWM>,<LoadDelayTime>\r\n
```

示例：
```
AT+MotorRunCycle=1,1000,5000,2000,2,1000,1000,1000
```

参数说明：
- MainMotorId: 主电机ID
- TargetSpeed: 目标转速（RPM）
- ForwardRunTime: 正转运行时间（ms）
- StopIntervalTime: 停止间隔时间（ms）
- LoadMotorId: 负载电机ID
- ForwardLoadPWM: 正转负载PWM（0-10000）
- ReverseLoadPWM: 反转负载PWM（0-10000）
- LoadDelayTime: 负载延迟时间（ms）

**停止测试**
```
AT+MotorStop=1\r\n
```
参数：电机对ID（1或2）

## 4. 常见问题

### Q1: TCP服务器无法启动
**A:** 
- 检查端口是否被占用（可尝试更改端口号）
- 以管理员权限运行程序
- 检查Windows防火墙设置

### Q2: 客户端无法连接
**A:**
- 确认服务器IP地址正确
- 检查防火墙是否阻止连接
- 验证网络连通性（ping测试）
- 确认端口号一致

### Q3: 数据库连接失败
**A:**
- 确认SQL Server服务正在运行
- 检查用户名密码
- 确保SQL Server允许TCP/IP连接
- 检查SQL Server配置管理器中的网络配置

### Q4: 设备连接后无响应
**A:**
- 在"Manage Devices"中查看设备是否在列表中
- 检查设备是否正确发送状态数据
- 验证数据格式是否符合协议规范
- 查看服务器状态消息

### Q5: 数据未保存到数据库
**A:**
- 确认数据库已连接（绿色指示灯）
- 检查数据库用户权限
- 查看数据库表是否创建成功
- 检查SQL Server日志

## 5. 性能优化建议

1. **网络优化**
   - 使用有线网络代替WiFi
   - 确保网络延迟低于50ms
   - 避免网络拥堵时段

2. **数据库优化**
   - 定期清理历史数据
   - 为常用查询添加索引
   - 使用批量插入减少数据库压力

3. **系统优化**
   - 关闭不必要的后台程序
   - 确保系统资源充足
   - 定期重启服务器

## 6. 安全建议

1. **网络安全**
   - 使用防火墙限制访问IP
   - 考虑使用VPN或专用网络
   - 定期更新系统补丁

2. **数据库安全**
   - 使用强密码
   - 限制数据库用户权限
   - 定期备份数据库
   - 启用SQL Server审计

3. **应用安全**
   - 不要在公网开放服务
   - 定期检查日志
   - 使用最小权限原则

## 7. 技术支持

如遇到问题，请提供以下信息：
- 错误消息截图
- 系统日志
- 网络环境描述
- 操作步骤重现

祝您使用愉快！
