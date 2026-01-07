# ?? 设备监控功能实现总结

## ? 已实现功能

### 1. 设备监控界面 (`DeviceMonitorWindow`)
- **通用设计**：为每个设备提供统一的监控界面。
- **四电机布局**：界面分为四个区域，分别对应设备的 4 个电机。
- **状态显示**：
  - 电压 (mV)
  - 电流 (mA)
  - 旋转方向 (CW/CCW)
  - 速度
  - 温度
  - 运行状态 (Running 标记)
- **控制操作**：
  - **运行**：设置 PWM、运行时间、方向，发送 `AT+MotorRun` 命令。
  - **停止**：发送 `AT+MotorStop` 命令。
  - **状态上报**：设置上报周期，发送 `AT+MotorStatusUpLoad` / `AT+MotorStatusUpLoadStop` 命令。
  - **单次查询**：发送 `AT+MotorStatusQuery` 命令。

### 2. 命令解析服务 (`CommandParserService`)
- 实现了对新 AT 命令格式的解析：
  `AT+MotorStatusQuery=设备ID,电机号,使能状态,电压,电流,方向,温度,速度,错误码,硬件版本`
- 解析结果映射到 `DeviceMotorStatus` 模型。

### 3. TCP 服务增强 (`TcpServerService`)
- 集成了 `CommandParserService`。
- 新增 `DeviceStatusReceived` 事件，用于分发解析后的设备状态。
- 新增了所有必要的控制命令发送方法 (`MotorRunAsync`, `MotorStopAsync` 等)。

### 4. 主界面集成
- 在主界面的设备列表 (`DataGrid`) 中添加了 **双击事件**。
- 双击任意已连接的设备行，即可打开该设备的监控窗口。
- 支持同时打开多个设备的监控窗口。

## ?? 使用说明

1. **启动服务器**：在主界面设置端口并启动 TCP 服务器。
2. **连接设备**：等待设备连接，设备列表会显示已连接的客户端。
3. **打开监控**：**双击** 设备列表中的某一行。
4. **监控与控制**：
   - 在弹出的窗口中查看 4 个电机的实时状态。
   - 使用下方的控制面板发送控制指令。

## ?? 注意事项
- 由于 XAML 编译器的编码限制，监控界面中的部分中文标签暂时使用了英文 (如 "Motor #", "Voltage", "Run" 等)，功能完全正常。
- 确保设备发送的状态数据格式严格符合 `AT+MotorStatusQuery=...` 格式，否则无法正确解析。
