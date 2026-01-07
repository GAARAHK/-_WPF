# 实验室测试系统 - TCP通信与数据库功能说明

## 更新内容

系统已成功升级，从串口通信改为TCP通信，并添加了完整的数据库功能。

## 主要功能

### 1. TCP服务器通信

#### 启动TCP服务器
- 在主界面输入TCP端口（默认：8888）
- 点击"Start Server"按钮启动服务器
- 服务器将监听所有网络接口，等待客户端连接

#### 客户端连接流程
1. 客户端设备连接到服务器IP和端口
2. 服务器自动接受连接并记录客户端信息
3. 服务器自动发送`AT+MotorGetDevID`命令查询设备ID
4. 客户端返回设备ID后，系统记录该设备

#### 支持的AT命令
- `AT+MotorGetDevID` - 查询设备ID
- `AT+MotorSetDevID=<id>` - 设置设备ID
- `AT+MotorRunCycle=...` - 启动循环测试（自动生成）
- `AT+MotorStop=<pairId>` - 停止指定电机对

### 2. 设备管理

点击"Manage Devices"按钮打开设备管理窗口：

#### 功能列表
- **查看已连接设备**：显示所有在线设备的信息
  - Client ID（连接标识）
  - Device ID（设备标识）
  - IP地址和端口
  - 连接时间

- **设置设备ID**：
  1. 选择目标设备
  2. 输入新的Device ID
  3. 点击"Set ID"按钮

- **发送自定义命令**：
  1. 选择目标设备
  2. 输入AT命令
  3. 点击"Send"发送到单个设备

- **广播命令**：
  - 输入AT命令
  - 点击"Broadcast Command"发送到所有设备

### 3. 工况配置

点击"Work Conditions"按钮打开工况配置窗口：

#### 预设工况
系统包含以下预设工况：
1. **Standard Test**（标准测试）
   - 目标转速：1000 RPM
   - 运行时间：5秒
   - 负载PWM：1000

2. **High Speed Test**（高速测试）
   - 目标转速：3000 RPM
   - 运行时间：3秒
   - 负载PWM：2000

3. **Endurance Test**（耐久测试）
   - 目标转速：1500 RPM
   - 运行时间：10秒
   - 负载PWM：1500

#### 配置参数
- **时序参数**：
  - 负载延迟时间（ms）
  - 正转运行时间（ms）
  - 停止间隔时间（ms）

- **主电机设置**：
  - 目标转速（RPM）
  - 速度控制模式开关
  - PID参数（P、I、D）

- **负载电机PWM设置**：
  - 正转负载PWM（0-10000）
  - 反转负载PWM（0-10000）

#### 应用工况
- **Apply to Selected Device**：应用到选定设备
- **Broadcast to All**：广播到所有设备

### 4. 数据库连接

点击"Database"按钮打开数据库连接窗口：

#### 连接步骤
1. 输入SQL Server信息：
   - Server IP（服务器IP地址）
   - Database Name（数据库名称，默认：MotorTestDB）
   - Username（用户名，默认：sa）
   - Password（密码）

2. 点击"Test Connection"测试连接

3. 连接成功后点击"Connect"

4. 系统自动初始化数据库表结构

#### 数据库表结构

**TestRecords（测试记录表）**
- Id - 主键
- DeviceId - 设备ID
- MotorId - 电机ID
- TestTime - 测试时间
- IsQualified - 是否合格
- AverageSpeed - 平均速度
- AverageCurrent - 平均电流
- AverageTemperature - 平均温度
- TestDuration - 测试时长
- Remarks - 备注

**CurrentData（电流数据表）**
- Id - 主键
- DeviceId - 设备ID
- MotorId - 电机ID
- RecordTime - 记录时间
- Current - 电流值

**PositionData（位置数据表）**
- Id - 主键
- DeviceId - 设备ID
- MotorId - 电机ID
- RecordTime - 记录时间
- Position - 位置
- Speed - 速度

**DeviceLogs（设备日志表）**
- Id - 主键
- DeviceId - 设备ID
- LogTime - 日志时间
- LogLevel - 日志级别
- Message - 消息内容

### 5. 数据通信协议

#### 客户端发送格式
```
STATUS:<MotorId>,<Speed>,<Current>,<Temperature>,<State>\r\n
DEVID:<DeviceId>\r\n
```

示例：
```
STATUS:1,1500.5,2.3,35.2,Running
STATUS:2,1480.2,2.1,33.8,Running
DEVID:DEVICE001
```

#### 服务器命令格式
```
AT+MotorRunCycle=<MainMotorId>,<TargetSpeed>,<ForwardRunTime>,<StopIntervalTime>,<LoadMotorId>,<ForwardLoadPWM>,<ReverseLoadPWM>,<LoadDelayTime>\r\n
```

示例：
```
AT+MotorRunCycle=1,1000,5000,2000,2,1000,1000,1000
```

## 状态指示器

主界面底部显示系统状态：
- ?? 绿灯：已连接/运行中
- ?? 红灯：未连接/已停止

状态项：
- **TCP Server**：TCP服务器状态
- **Database**：数据库连接状态

## 使用流程

### 典型测试流程

1. **启动TCP服务器**
   - 输入端口号（默认8888）
   - 点击"Start Server"

2. **连接数据库**（可选）
   - 点击"Database"
   - 输入数据库连接信息
   - 点击"Connect"

3. **等待设备连接**
   - 客户端设备连接到服务器
   - 在"Manage Devices"中查看连接的设备

4. **配置设备ID**
   - 打开"Manage Devices"
   - 为新设备设置唯一的Device ID

5. **配置测试工况**
   - 打开"Work Conditions"
   - 选择或创建工况配置
   - 调整参数

6. **启动测试**
   - 选择工况后点击"Broadcast to All"
   - 或在主界面点击每个电机对的"Start"按钮

7. **监控测试**
   - 实时查看电机速度、电流、温度
   - 数据自动保存到数据库（如已连接）

8. **停止测试**
   - 点击"Stop"按钮停止测试

## 技术架构

- **通信协议**：TCP/IP
- **数据库**：SQL Server（使用System.Data.SqlClient）
- **框架**：.NET 8.0 WPF
- **架构模式**：MVVM

## 注意事项

1. **防火墙设置**：确保TCP端口未被防火墙阻止
2. **数据库权限**：确保数据库用户有创建表的权限
3. **网络配置**：客户端需能访问服务器IP地址
4. **数据安全**：生产环境建议使用加密连接
5. **并发连接**：系统支持多个客户端同时连接

## 故障排除

### TCP连接失败
- 检查端口是否被占用
- 检查防火墙设置
- 验证客户端IP连通性

### 数据库连接失败
- 验证SQL Server服务是否运行
- 检查用户名密码是否正确
- 确认SQL Server允许远程连接
- 检查网络连接

### 设备无响应
- 检查TCP连接是否正常
- 验证命令格式是否正确
- 查看设备管理器中设备状态

## 开发信息

- 开发框架：.NET 8.0
- UI框架：WPF
- 数据库：SQL Server
- 通信：TCP Socket
