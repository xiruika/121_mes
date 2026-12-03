# 121MESOrigin 渐进式重构方案

> 侦察日期：2026-12-03  
> 本轮范围：只读侦察、目标架构与迁移方案；除本文件外未修改或新增源码。  
> 加密处理：读取前扫描到 OneDLP 文件头；使用指定解密程序原地处理，程序报告“成功 208、跳过 195、失败 0”；处理后复查 403 个文件，剩余加密文件 0。  
> 证据约定：`文件:行号` 均指当前工作区内的实际源码或配置；没有直接证据的判断标记为【假设】或【推断】。

## 待确认（最多 5 项，均给出默认建议）

1. **运行期热插拔的准确等级是什么？**  
   默认建议：允许把已经加载的功能实例 Mount/Unmount；替换 DLL 或第三方驱动版本需要重启。若必须在不中断整机的情况下替换 DLL，则设备驱动和对应功能必须走进程外隔离。

2. **是否允许把当前两个逻辑端口 `Com_Signal`、`Com_Mes` 合并为同一物理 PLC 的单连接、单 Worker？**  
   默认建议：允许。配置显示二者连接同一个 `192.168.3.100:44818`，必须由一个所有者串行读写；合并前需由 PLC/工艺人员确认请求顺序和握手不会因此变化。

3. **MES 断网时，登录、进站、出站和关键追溯应 fail-closed、临时放行还是排队后补？**  
   默认建议：关键追溯默认 fail-closed；设备状态、报警、结果类事件持久化后重传；任何“临时放行”都必须有权限、时限和审计。

4. **停止时的具体逻辑安全态是什么？**  
   默认建议：停止新业务命令，允许在截止时间内完成已发的 PLC 结果握手；超时则由 PLC 侧联锁处置，软件不臆测或强制清零安全输出。具体地址、信号和超时需设备工程师给出。

5. **迁移期间是否固定保留 .NET Framework 4.8、WinForms 和现有第三方二进制？**  
   默认建议：是。首轮重构不升级框架、不替换 `PLC.dll` 等二进制，先完成运行时边界和适配层；确认迁移收益后再单独决策升级。

---

## 已确认事实与工作假设

### 事实

- 技术栈为 C#、.NET Framework 4.8、WinForms。见 `MESAPP/MESAPP.csproj:11`、`MESAPP/App.config:4`、`MESAPP/Program.cs:15`、`MESAPP/MainForm.Designer.cs`（完整 WinForms 设计器文件）。
- 解决方案包含 8 个项目：`MESAPP`、`ComModule`、`Enity`、`DataSet`、`LogModule`、`ConfigModule`、`LoginModule`、`MesMoudle`。见 `MESAPP.sln:6-20`。
- 主程序入口唯一，使用进程互斥后启动 `MainForm`。见 `MESAPP/Program.cs:16-26`。
- 当前活动 PLC 配置是 OMRON EtherNet/IP 风格端点，配置端口为 44818；`PlcType=2`。对 `MESAPP/Resources/Import/PLC.dll` 的反射显示 `EPLCType` 值 2 为 `OMRON_EIP`。见 `MESAPP/bin/Debug/SysConfig/PLC/PLCCom.ini:1-24`。
- 当前同一 PLC 端点被 `Com_Signal` 和 `Com_Mes` 两个逻辑端口分别加载并连接。见 `MESAPP/MainForm.cs:284-307`、`MESAPP/bin/Debug/SysConfig/PLC/PLCCom.ini:1-24`。
- 当前周期配置为 250 ms。见 `MESAPP/bin/Debug/SysConfig/SysParam/SysParam.ini:5`、`DataSet/PublicVar.cs:57`。
- 当前 UI 是 WinForms CodeBehind，没有 ViewModel、`INotifyPropertyChanged` 或 `ICommand` 实现；全仓检索无匹配。
- 当前不存在独立测试项目、模拟驱动或 CI 配置；仓库也没有 `.git` 元数据。
- `MESAPP/bin/Debug` 中存在 2026-09-24 生成的 `MESAPP.exe` 和 `MESAPP.pdb`，只能证明曾构建过，不能证明当前源码在 2026-12-03 可重新构建。

### 假设

- 【假设 A1】系统目标运行方式包含 7x24 连续生产，停机窗口有限。仓库没有正式 SLA 文档。
- 【假设 A2】C/D/E 是同一整机上的三个工艺工位，而不是三套可独立停机的 PLC。源码用 `C_Sepa`、`D_Sepa`、`E_Sepa` 等类型区分工位，见 `DataSet/ParamSet.cs:27-55`。
- 【假设 A3】当前扫码枪、称重和工艺信号均经 PLC 地址进入系统；相机图片则经共享目录进入上传流程。源码没有直接 `SerialPort`、相机 SDK 或称重设备类，扫码相关数据来自 `EndPort.ReceiveScanSignal`，图片来自目录扫描：`MESAPP/MainForm.cs:2576-2656`。
- 【假设 A4】现有 `PLC.dll`、`MYSocket.dll`、`MysqlMoudle.dll`、`RabbitMQ.Client.dll` 等必须继续使用，不能先重写。
- 【假设 A5】当前代码原本可以构建；由于本轮唯一允许写入的交付物是本文档，未执行会写 `bin/obj` 的全量构建。

---

# 1. 现状盘点与问题清单

## 1.0 按严重度排序的结论

| 级别 | 问题 | 事实证据 | 直接后果 |
|---|---|---|---|
| P0 | 同一个物理 PLC 被两个线程/两个客户端分别读写，没有设备级单写者 | `MESAPP/MainForm.cs:290-307` 分别连接两个端口；`ComModule/EndPort.cs:82-85` 每端口起线程；`ComModule/EndPort.cs:205` 各建一个 `BaseCom`；配置文件两端点相同：`MESAPP/bin/Debug/SysConfig/PLC/PLCCom.ini:1-24` | 请求交错、握手被覆盖、难复现的偶发故障 |
| P0 | 关闭时强制终止线程，没有协作式 drain | `MESAPP/MainForm.cs:239-249`、`MESAPP/MainForm.cs:5546-5556`；阻塞等待点见 `MESAPP/MainForm.cs:444`、`MESAPP/MainForm.cs:3372`、`MESAPP/MainForm.cs:3546` | 状态、文件、句柄、Socket 可停留在半提交状态；与卸载/热插拔目标直接冲突 |
| P0 | 队列无界且部分队列在锁内被一次性排空 | `ComModule/EndPort_Signal.cs:39-40,142-159`；`ComModule/EndPort_Mes.cs:43-44,142-159`；`Enity/ALogHelper.cs:18,38,77-81`；`LogModule/Logger_Data.cs:21,31,43-47`；`MESAPP/MainForm.cs:86,309,3336` | 突发流量导致内存增长、周期抖动、停机耗时不可控 |
| P0 | MES 断网持久化语义不完整，补传会删除未确认数据 | 仅进站/出站写入离线 XML：`MESAPP/MainForm.cs:4409-4413,4534-4540`；上传后不判断结果直接删除：`MESAPP/MainForm.cs:4610-4618,4634-4642` | 断电、服务端失败或超时后存在数据丢失 |
| P0 | 大量可变全局状态被多个线程直接读写 | `MesParam.Instance` 在 `MESAPP/MainForm.cs` 出现 494 次；`PublicVar.Instance` 在该文件出现 30 次；`MesParam.SaveParam()` 从 UI、PLC 单元和 MES 流程共 21 处调用 | 参数半更新、序列化失败、字典并发异常、批次数据错配 |
| P0 | 后台线程直接碰 UI 或同步跨线程调用 UI | `MESAPP/MainForm.cs:505-507`；`MESAPP/MainForm.cs:3555-3579`；`MESAPP/MainForm.cs:3598-3599`；无数同步 `Invoke` 见 1.B.4 | 偶发跨线程异常、UI 卡顿反向阻塞采集、关闭时死锁 |
| P1 | 运行时修改通讯配置没有可靠停止/重启协议 | `ComModule/ComSettingForm.cs:459-487`；`ComModule/EndPort.cs:259-270` 关闭只置 `IsAlive=false`，而 `ComModule/EndPort.cs:197-220` 的连接流程不会重新置为 true | 修改 PLC 参数后监控线程可能已退出；旧 `Connected` 状态还可能使重连分支不再执行 |
| P1 | 当前“插件”只是固定项目引用、内嵌 DLL 和同程序集反射，不是生命周期插件系统 | `ComModule/ComFactory.cs:14-24` 只扫描 `ComModule` 自身；`MESAPP/MESAPP.csproj:183-230` 固定嵌入 DLL；`MESAPP/LoadResourceDll.cs:50-98` 只做依赖加载 | 无法安全增删功能、无法统一卸载、无法验证契约版本 |
| P1 | 无仿真、无自动化测试、无可重复的无硬件端到端路径 | 全仓无测试项目；检索 `simulat|fake|mock|stub` 无结果；`MESAPP/MainForm.cs:284-307` 启动即连接真实端口 | 每次迁移只能依赖人工和硬件现场，回归成本高 |

## 1.A 现有通讯实现清单

| 通讯组件 | 位置/类 | 协议与作用 | 连接与调度方式 | 当前线程安全结论 | 证据 |
|---|---|---|---|---|---|
| PLC 通讯库 | `MESAPP/Resources/Import/PLC.dll`，`PLC.BaseCom` | 二进制库公开类型可覆盖 `MELSEC_MC`、`OMRON_FINS`、`OMRON_EIP`、`BECKHOFF_ADS`、`MODBUS_TCP`、`MODBUS_RTU`、`MODBUS_ASCII` | 由 `BaseCom.CreateInstance(name, PLCInfo)` 创建，提供同步 `Connect/Reconnect/Read/Write/Close` | 本仓库没有库源码；不能假设同一库对象可被多个线程安全调用。即使库内部线程安全，也不能解决同一 PLC 的业务级写顺序问题 | `ComModule/EndPort.cs:44-46,197-227`；对 `PLC.dll` 的反射结果 |
| 信号逻辑端口 | `ComModule/EndPort_Signal.cs`，`EndPort_Signal` | 当前实际使用 OMRON EIP；负责信号读取、扫码、上下机、权限、参数下发等 | 每个端口一个后台线程；250 ms 周期；200 ms 重连判断；线程内依次执行全部 `ComUnit` | 只对本实例的 `_SafeLock` 和写队列加锁；不与另一端口共享 PLC 级所有权 | `ComModule/EndPort_Signal.cs:20-45,55,68-72,74-136,142-159,202-205` |
| MES 流程逻辑端口 | `ComModule/EndPort_Mes.cs`，`EndPort_Mes` | 当前实际使用 OMRON EIP；负责 MES 触发位、电芯数据读取、设备状态和码替换握手 | 与 Signal 端口同 IP/端口，但独立线程、独立 `BaseCom` | 单端口内部串行；跨 `EndPort_Signal` 不是单写者 | `ComModule/EndPort_Mes.cs:24-45,59,70-75,78-138,142-159`；`MESAPP/bin/Debug/SysConfig/PLC/PLCCom.ini:16-24` |
| 设备功能适配器 | `ComModule/ComUnit_*.cs`，`ComUnit` 子类 | 直接实现 PLC 地址级业务读写，并不是独立传输协议 | 由 `EndPort` 装载并按其列表顺序逐个调用；`AddExecuteUnit` 追加写请求 | 依赖所属端口线程串行；自身没有独立线程安全边界；公开 `EndPort` 字段 | `ComModule/ComUnit.cs:17-67`；`ComModule/ComFactory.cs:20-24` |
| MES HTTP | `MesMoudle/MesInterface.cs`，`MesInterface`；`MesMoudle/HttpUtil.cs`，`HttpUtil` | HTTP JSON 请求，覆盖登录、工单参数、状态/报警、上料/下料、上下机、进站/出站、过程参数 | 同步 `HttpWebRequest`；`Post` 超时 15 秒；`HttpRequest` 超时 500 秒；无统一重试/熔断 | 静态工具本身无共享请求对象；但同一个 `MesClient` 被 UI 与后台线程共同调用，`MesInterface` 内 `Random` 不是线程安全的 | `MesMoudle/HttpUtil.cs:72-103,113-138`；`MesMoudle/MesInterface.cs:38-115,297-300`；`MESAPP/MainForm.cs:5517-5527` |
| RabbitMQ | `MesMoudle/RabbitMQService.cs`，`RabbitMQService` | AMQP 发布/消费 | 类存在，但 `MesInterface.Connect()` 中初始化代码被注释；当前配置的 MQ 用户、交换机、队列也为空 | 当前不是活动链路；消费回调为 `async`，但没有取消和 drain 协议 | `MesMoudle/MesInterface.cs:20-35`；`MesMoudle/RabbitMQService.cs:30-81`；`MESAPP/bin/Debug/SysConfig/MesParam/MesParam.xml:18-23` |
| 客户端 Socket 服务 | `MESAPP/MainForm.cs`，`MYSocket.SocketServer` | TCP 命令/数据桥接，外部客户端与 MESAPP 收发订单和报警信息 | 由 UI 启动；服务器地址由配置文件给出 | 本仓库没有 `MYSocket.dll` 源码；回调线程未在源码声明。入口对部分列表加了锁，但没有统一消息总线 | `MESAPP/MainForm.cs:47,2122-2160,2207-2313,2324-2334,2351-2353`；`MESAPP/bin/Debug/SysConfig/ServerNet.xml:1-5` |
| MySQL | `MESAPP/Resources/Import/MysqlMoudle.dll` 引用，`MysqlModule` | 用户、错误码、生产查询、备份 | `MysqlClient` 字段存在，但唯一初始化代码被注释 | 当前实例始终为 null；UI handler 直接访问；这部分不是可运行链路 | `MESAPP/MainForm.cs:51,200-201,921-950,2719-3048,3261-3310` |
| 共享目录/图片 | `MESAPP/MainForm.cs` 中 `UploadPictrueFunc`、`ObtainProcessParFunc` | 网络共享路径上的 NG 图片、参数文件 | 独立轮询线程/临时线程，Ping + 目录扫描 + HTTP/文件复制 | 无统一超时、取消、去重或持久化状态；UI 可启动多个实例 | `MESAPP/MainForm.cs:2576-2668,6057-6092` |

结论：当前没有“每个设备独立 `IDeviceChannel`”的边界。实际设备接入主要是一个 `BaseCom` PLC 库、一个 TCP Socket 服务、一个 HTTP MES 客户端及文件共享，RabbitMQ 和 MySQL 当前均未真正启动。扫码、称重和多数流程信号都通过 PLC 地址进入系统，而不是独立外设驱动。

## 1.B 现有并发账本

### 1.B.1 线程、Task、Timer 与周期循环

| 文件:行号 | 调用/对象 | 用途 | 风险 |
|---|---|---|---|
| `Enity/ALogHelper.cs:47-48` | 新线程 | 全局报警日志写线程 | `while (true)`、无停止协议、无界队列；见 `Enity/ALogHelper.cs:108-129` |
| `LogModule/Logger_Data.cs:93-94` | 新线程 | 每个 `Logger_Data` 实例一个写日志线程 | `Logger` 有 `Log`、`Data` 两个静态实例，见 `LogModule/Logger.cs:14-15`；不 Join、停止无唤醒 |
| `ComModule/EndPort.cs:82-85` | 每端口新线程 | 执行端口监控循环 | 两个逻辑端口各一连接、各一线程；见 `MESAPP/MainForm.cs:290-302` |
| `MESAPP/MainForm.cs:100-101` | 统计线程 | 消耗统计队列 | 退出只 `Set` 事件，不 Join；见 1.B.3 |
| `MESAPP/MainForm.cs:203-205` | 总监控线程 | 扫码匹配、权限、备份、统计、连接状态 | 200 ms 轮询中有网络/数据库/UI 操作；见 `MESAPP/MainForm.cs:1090` |
| `MESAPP/MainForm.cs:317-319` | 订单监控线程 | 从 socket/MES 订单队列转发到设备 | `WaitOne` 阻塞；关闭时未见对应 `OrderInfoEvent.Set()` |
| `MESAPP/MainForm.cs:867-869` | 临时线程 | 电芯数据替换/聚合 | 每次来任务裸起线程，没有并发上限或统一取消 |
| `MESAPP/MainForm.cs:995-997` | 临时线程 | MySQL 月备份 | 同一功能可重复进入；无 Join |
| `MESAPP/MainForm.cs:1010-1012` | 临时线程 | MySQL 补备份 | 同上 |
| `MESAPP/MainForm.cs:3090-3091` | 临时线程 | 产品数据导出 | UI 可重复启动 |
| `MESAPP/MainForm.cs:3253-3254` | 临时线程 | 参数修改记录导出 | 同上 |
| `MESAPP/MainForm.cs:3415-3416` | 新统计显示线程 | 切到统计页时启动 | 每次切页都可能新建线程；退出靠共享布尔及事件 |
| `MESAPP/MainForm.cs:4555-4557` | 新离线补传线程 | MES 恢复在线后补传 | 关闭时被强制终止；见行 245-246 |
| `MESAPP/MainForm.cs:5525-5527` | MES 监控线程 | 状态、报警、上下料、进站/出站、过程参数 | 同步 HTTP 在循环内执行；见 `MESAPP/MainForm.cs:3805-4579` |
| `MESAPP/MainForm.cs:5539-5541` | 图片上传线程 | 共享目录图片上传 | 会被强制终止：`MESAPP/MainForm.cs:5546-5547,5555-5556` |
| `MESAPP/MainForm.cs:6042-6044` | 临时线程 | 参数文件下发共享目录 | 每次点击可新增线程 |
| `ComModule/ComSettingForm.cs:662-664` | 临时线程执行 `async void PingIPAsync` | 网段扫描 | `async void` 顶层异常无统一捕获；每 IP 一任务 |
| `ComModule/ComSettingForm.cs:1059-1060` | 临时线程 | 搜索 MySQL 可执行文件 | 无取消；通过 `Invoke` 回 UI |
| `Enity/TreeViewHelper.cs:128-152` | `Task[]` + `Task.WaitAll` | 每个目录递归启动任务 | 目录数和递归深度决定并发，父任务等待子任务可造成线程池饥饿；未处理 `treeNodes[i] == null` |

补充：

- 未发现 `System.Threading.Timer`、`System.Timers.Timer`、`System.Windows.Forms.Timer` 或 WPF `DispatcherTimer` 实例。
- 周期执行实际由 `Stopwatch + Thread.Sleep` 或 `DateTime.Now` 手写实现，例如 `ComModule/EndPort_Mes.cs:86-101,165-205`、`ComModule/EndPort_Signal.cs:82-97,165-205`、`ComModule/ComUnit_HeartBeat.cs:43-54`。
- `Thread.Sleep`/阻塞等待集中在：`Enity/ALogHelper.cs:128`；`LogModule/Logger_Data.cs:82`；`ComModule/EndPort_Mes.cs:205`；`ComModule/EndPort_Signal.cs:205`；`MESAPP/MainForm.cs:82,1090,2616,2646,4578,4615,4639`。
- `.Result` 阻塞点：`ComModule/ComSettingForm.cs:710`、`Enity/ProcessHelper.cs:42-43`。

### 1.B.2 Task/async 调用点

| 文件:行号 | 用途 | 风险 |
|---|---|---|
| `ComModule/ComSettingForm.cs:667` | `async void PingIPAsync` | 顶层未捕获异常；无取消 |
| `ComModule/ComSettingForm.cs:699-709` | 每个 IP 建任务并用 `Task.WhenAny` 等待 | 任务数量由 IP 范围决定；`tasks.Where(...).ToArray()` 反复分配 |
| `ComModule/ComSettingForm.cs:732-744` | `PingAsync` | 网络任务与 UI 生命周期未绑定 |
| `Enity/TreeViewHelper.cs:128-152` | 目录递归并行任务 | 递归任务爆炸、线程池饥饿 |
| `MesMoudle/RabbitMQService.cs:54-75` | `Func<string, Task>` 消费回调 | 当前未启用；关闭时不等待处理中的消息 |

### 1.B.3 显式锁和同步点

| 文件:行号 | 锁对象/同步原语 | 用途 | 风险 |
|---|---|---|---|
| `Enity/ALogHelper.cs:55,67,77,114,144,156` | `AlarmInfoDataLock`、`LogDataSaveLock` | 日志列表和保存队列 | 保存队列无界；`ObservableCollection` 事件在锁外触发 |
| `ComModule/EndPort.cs:99,160,179,231,246,267` | `_SafeLock` | 注册/注销、重连、连接状态、关闭 | 连接对象仍可被非锁代码访问；锁只覆盖单端口 |
| `ComModule/EndPort_Signal.cs:68,129,142,152` | `ExecuteUnitLock`、`_SafeLock` | 写请求入队及取出，全部单元执行 | 有界性缺失；锁内在端口执行写，延长锁持有时间 |
| `ComModule/EndPort_Mes.cs:72,131,142,152` | `ExecuteUnitLock`、`_SafeLock` | 同上 | 同上 |
| `ComModule/ComUnit_CodeReplace.cs:256` | `MesParam.Instance.CodeReplaceLock` | 码替换队列读取和保存 | 保存配置仍在锁内进行，I/O 拉长临界区 |
| `DataSet/ParamSet.cs:499,521,573,581` | `saveLock` | 明细统计增删和快照 | 仅保护 `Details`，不保护其他大量计数字段 |
| `LoginModule/LoginHelper.cs:27` | `_Lock` | 单例初始化 | 只保证构造，不保证对象后续可变状态 |
| `LoginModule/ExtraLoginHelper.cs:21` | `_Lock` | 单例初始化 | 同上 |
| `LogModule/Logger_Data.cs:43,57,88,101` | 队列锁、线程锁 | 日志入队/出队、线程启停 | 停止不唤醒阻塞线程；队列无界 |
| `MESAPP/MainForm.cs:399,446` | `OrderInfoLock` | 订单队列 | 无界；关闭不释放阻塞等待 |
| `MESAPP/MainForm.cs:412,514` | `ScanSignalLock` | 扫码信号列表 | 锁外先检查 `Count`，再锁内处理 |
| `MESAPP/MainForm.cs:422` | `UnloadSignalLock` | 下料数据列表 | 列表无界 |
| `MESAPP/MainForm.cs:432,4203` | `InstallCodeLock` | 上机码列表 | 列表无界 |
| `MESAPP/MainForm.cs:858` | `MesParam.Instance.CodeReplaceLock` | 取码替换任务 | 锁内同步保存整个 XML |
| `MESAPP/MainForm.cs:1635` | `MachProcCollLock` | 过程参数列表 | 工作线程生成后入队 |
| `MESAPP/MainForm.cs:1761` | `OutboundDataLock` | 出站数据列表 | 工作线程生成后入队 |
| `MESAPP/MainForm.cs:2220,3844` | `EquipAlarmLock` | 报警列表 | 锁外读取 `Count`，再快照清空 |
| `MESAPP/MainForm.cs:2269,4367` | `InboundDataLock` | 进站列表 | 同上 |
| `MESAPP/MainForm.cs:2292` | `ScanSignalLock` | Socket 回调写入扫码结果 | MES/监控线程共享 |
| `MESAPP/MainForm.cs:3359,3375` | `StatisticsLock` | 统计队列 | 无界 |
| `MESAPP/MainForm.cs:3587,3728,3741,3754,3767,3788` | `StatisticsDetailsLock` | 分页与详情 | UI 线程与统计线程共同操作大量非快照状态 |
| `MESAPP/MainForm.cs:3884` | `UnloadSignalLock` | 下料快照 | 锁外先判断 `Count` |
| `MESAPP/MainForm.cs:4427` | `MachProcCollLock` | 过程参数快照 | 列表清空后才处理 |
| `MESAPP/MainForm.cs:4467` | `OutboundDataLock` | 出站快照 | 同上 |
| `DataSet/PublicVar.cs:25` | `_Lock` | 单例初始化 | 不保护后续公开字段 |
| `MesMoudle/MesParam.cs:28` | `_Lock` | 单例初始化 | 不保护后续公开字段 |

### 1.B.4 UI Dispatcher/Invoke 调用点

当前 UI 技术是 WinForms，没有 WPF `Dispatcher`；对应问题是 `Control.Invoke/BeginInvoke/InvokeRequired`。

| 文件 | 行号 | 用途 | 风险 |
|---|---|---|---|
| `ComModule/ComSettingForm.cs` | `516,1014` | 对 `Action` 做异步委托调用 | 这是 delegate `BeginInvoke`，不是控件调度；异常无法直接传回原调用方 |
| `ComModule/ComSettingForm.cs` | `670,680,690,718,1069,1085,1093,1112` | 后台 Ping/文件搜索回 UI | 多个同步 `Invoke`，窗口关闭时可能抛出对象已释放 |
| `MESAPP/MainForm.cs` | `373` | 更新通讯单元树 | 配置线程同步等待 UI |
| `MESAPP/MainForm.cs` | `630,638,646,654,662,670,678,686,694,702,710,718,726,734,742,750,758,766,774,782,790,798,806,814,822,830` | 每个扫码类型单独跨线程写一个 TextBox | 无批量合帧，30 余分支重复 UI 调度 |
| `MESAPP/MainForm.cs` | `960,967` | 权限校验结果写员工号 | 工作线程同步等待 UI |
| `MESAPP/MainForm.cs` | `2447` | 登录状态更新 | 静态登录事件可来自任意线程 |
| `MESAPP/MainForm.cs` | `2525,2528` | 日志 DataGridView 更新 | 单行同步调用，没有批量更新 |
| `MESAPP/MainForm.cs` | `3153,3166` | 导出按钮组启停 | 后台导出期间同步 UI |
| `MESAPP/MainForm.cs` | `3560,3564,3662,3669,3684,3691,3704,3714` | 统计网格、分页器 | 与直接跨线程访问混合，见下一条 |
| `MESAPP/MainForm.cs` | `4093,4097,4101,4105,4109,4113,4117,4121,4125,4129,4133,4137,4141,4145,4149,4153,4157,4161,4165,4169,4173,4177,4181,4185` | 下料成功后清空显示码 | 重复分支，无法统一节流 |
| `MESAPP/MainForm.cs` | `4215,4218,4221,4224,4227,4230,4233,4236` | 上机码写入活动区 | 没有 ViewModel 状态 |
| `MESAPP/MainForm.cs` | `4313,4318,4323,4328,4333,4338,4343,4348` | 上机成功写入显示区 | 同上 |
| `MESAPP/MainForm.cs` | `5783` | 工单列表回写 UI | 后台请求完成后再同步 UI |

直接跨线程访问但未包 `Invoke` 的高风险点：

- `MESAPP/MainForm.cs:505-507` 在 `MonitorThread` 中直接改 `ts_ComState.Image`。
- `MESAPP/MainForm.cs:3555-3579` 在统计显示线程中直接读取/修改 `dataGridView4.Rows` 和单元格。
- `MESAPP/MainForm.cs:3598-3599`、`MESAPP/MainForm.cs:3647` 在后台线程直接读 WinForms 控件属性。

其他“跨组件回调”入口：

- `ComModule/EndPort.cs:27,32,301,306,311,316` 在端口线程触发静态/实例事件。
- `Enity/ALogHelper.cs:53,65,142` 在调用方或日志线程触发 UI 订阅事件。
- `LoginModule/LimitManager.cs:61`、`LoginModule/LoginHelper.cs:231`、`LoginModule/ExtraLoginHelper.cs:59` 在登录模块线程触发 UI 更新。

## 1.C 现有业务功能与可插件化候选

| 候选 ID | 当前功能 | 现有类/方法 | 直接耦合点 | 建议归属 Worker |
|---|---|---|---|---|
| C-01 | 心跳 | `ComUnit_HeartBeat.Execute` | 直接 `EndPort.Client.Write`；250 ms 判断 | `plc.main` 周期任务 |
| C-02 | 订单/采集信号触发 | `ComUnit_AcqSignal.Execute/Write` | 直接读写 PLC；触发 `EndPort.ReceivedOrderInfoEvent`；写日志 | `plc.main` |
| C-03 | 扫码信号接收与匹配 | `ComUnit_ScanSignal` + `MainForm.MonitorFunc` | PLC 读写、`EndPort.Receive*`、`PublicVar`、UI TextBox、`MesParam` | `plc.main` 读；`mes.main` 校验；结果回 `plc.main` |
| C-04 | 零部件上机/下机 | `ComUnit_CompInstall`、`ComUnit_CompRemoval`、`MainForm.MesMonitorFunc` | PLC 读写、MES HTTP、`MesParam.ToolingUsageDict`、UI 字段 | `plc.main` + `mes.main` |
| C-05 | 下料码/用量上报 | `ComUnit_UnloadReport`、`ComUnit_ScanSignal` 的下料分支 | PLC、MES、`EquipUnloadDataList`、UI | `plc.main` + `mes.main` |
| C-06 | 员工权限校验 | `ComUnit_LimitVerify`、`MainForm.MonitorFunc` | `PublicVar.VerifyFlag/VerifyAccount`、MES、PLC 回写、UI | `plc.main` + `mes.main` |
| C-07 | 设备状态/报警 | `ComUnit_EquipState`、`OnReceiveClientData`、`MesMonitorFunc` | 全局 `MesParam.EquipState`、Socket 回调、MES HTTP | `plc.main` + `io.main` + `mes.main` |
| C-08 | MES 数据读取/码替换握手 | `ComUnit_ReadMData`、`ComUnit_CodeReplace` | PLC 读写、文件系统、`MesParam.CodeReplaceDataList`、日志 | `plc.main`；文件聚合归 `persist.main` |
| C-09 | 工艺参数获取/下发 | `ComUnit_ObtainProcPar`、`MainForm.ObtainProcessParFunc` | MES、共享目录、PLC 写、全局 `ObtainProcessParData` | `mes.main` + `plc.main` |
| C-10 | 进站/出站/过程参数/离线补传 | `MainForm.MesMonitorFunc`、`OfflineDataUploadFunc`、`MesInterface`、`HttpUtil` | MES HTTP、XML 文件、PLC 回写、`MesParam`、UI | `mes.main` + `persist.main` |
| C-11 | NG 图片上传 | `UploadPictrueFunc`、`UploadPictrue` | 共享目录、Ping、HTTP、删除文件 | `persist.main` |
| C-12 | 统计、查询、导出、用户/错误码/备份 | `StatisticsFunc`、`StatisticsDisplayFunc`、`MainForm` 多个按钮 handler | 大块 UI 状态、MySQL、CSV、`StatisticsData_Battery` | `analytics.main`；数据库访问归基础设施适配器 |
| C-13 | TCP 客户端命令桥 | `StartServer`、`OnReceiveClientData`、`SendOrderInfo` | Socket 库、`TriggerID`、PLC/扫码/MES列表 | `io.main` |

插件化时建议把“扫码接收”和“扫码业务决策”拆开：设备读取是 `plc.main` 的周期任务；MES 校验是 `mes.main` 的请求/超时状态机；结果回写 PLC 是发给 `plc.main` 的命令。这样不会因为 MES 15 秒超时阻塞全部 PLC 信号。

## 1.D UI 与逻辑耦合点

当前没有 MVVM；`MainForm` 同时承担 View、Controller、业务流程、设备编排和数据访问职责，文件有 5922 行。主要证据：

- `MainForm` 直接持有设备、MES、数据库和 Socket：`MESAPP/MainForm.cs:40-51`。
- 启动时直接创建两个 `EndPort`、加载二进制配置、连接并绑定事件：`MESAPP/MainForm.cs:284-307`。
- 直接读取 `ComUnits` 并做具体类型转换：`MESAPP/MainForm.cs:325-346`。
- UI 事件处理器直接调用 MES：例如登录 `MESAPP/MainForm.cs:5685-5686`、获取工单参数 `MESAPP/MainForm.cs:5749-5750`、手动下料 `MESAPP/MainForm.cs:6133`、状态上报 `6154`、下机 `6182`、寿命 `6305`、出站 `6657`、过程参数 `6695`、进站 `6726`、报警 `6753`。
- UI 事件处理器直接写 PLC 命令队列：`MESAPP/MainForm.cs:5703,5715,5729,6040`。
- 后台流程直接写 `MesParam`/`PublicVar`，再被 UI 直接读写；示例：`MESAPP/MainForm.cs:854-863,875-977,4193,4357,5637-5650`。
- 后台流程直接把业务结果写控件，而不是发布状态快照：`MESAPP/MainForm.cs:505-507,630-830,4093-4185,4215-4236,4313-4348`。
- MySQL 尚未初始化，但 24 处 handler/流程仍直接持有并使用 `MysqlClient`，见 `MESAPP/MainForm.cs:200-201` 与 `921,2719,2773,2831,2877,2924,2964,2995,3045,3199`。
- 配置窗体直接编辑全局单例：`ComModule/ComSettingForm.cs:601-616,1008-1011,1152-1157`。

## 1.E 共享状态与竞态风险

| 风险 | 具体并发点 | 后果 |
|---|---|---|
| 同一设备双写 | `EndPort_Signal` 与 `EndPort_Mes` 各自创建连接和线程；两者都可通过 `ComUnit_*.Write` 写 PLC | 握手结果、触发位、状态位可能相互覆盖 |
| `MesParam` 全局裸字段 | `MainForm` 494 处引用；`SaveParam()` 无统一对象锁，调用点覆盖 UI、MES 线程和 PLC 线程：`MesMoudle/MesParam.cs:305-307`，例如 `ComModule/ComUnit_CodeReplace.cs:259`、`MESAPP/MainForm.cs:4193,4357,5647` | 序列化过程中字段被改写、`Dictionary/List` 并发、配置文件半写 |
| XML 保存非原子 | `Enity/ExtensionHelper.cs:249-282` 最终以 `FileMode.Create` 直接覆盖 | 进程或磁盘异常会留下截断 XML |
| 工装使用状态 | `ComModule/ComUnit_CompInstall.cs:391,531-536` 与 `MESAPP/MainForm.cs:4080-4083,4295-4300,5393-5398` 直接读写同一个 `Dictionary<EScanType,bool>` | `Dictionary` 并发读写异常或状态丢失 |
| 权限信号 | `ComModule/ComUnit_LimitVerify.cs:156-157` 写 `PublicVar.VerifyFlag/VerifyAccount`，`MESAPP/MainForm.cs:875-877` 读取并清零 | 校验请求丢失或账号与标志错配 |
| MES 请求对象复用 | `MainForm` 的单一 `MesClient` 被 UI、监控线程、MES 线程共同调用；`MesMoudle/MesInterface.cs:297-300` 使用共享 `Random` 生成交易号 | `Random` 并发访问不是线程安全的；交易号冲突会影响幂等和追踪 |
| PLC 命令 ID | `MESAPP/MainForm.cs:2324-2333` 从 UI 和订单监控线程调用，`TriggerID++` 无同步 | 同 ID 重号、Socket 发送交错 |
| 统计数据 | `StatisticsData_Battery` 由监控线程初始化/保存、统计线程计算、UI 线程清零/筛选、显示线程读取：`MESAPP/MainForm.cs:1032-1071,3387-3390,3446-3488,3552-3601` | 丢失更新、分页错乱、跨线程异常 |
| 码替换标志 | `MESAPP/MainForm.cs:854-869` 读/写 `CodeReplacingFlag`，后台 worker 在 `MESAPP/MainForm.cs:1836-1838` 复位 | 无内存屏障，可能重复启动或长时间卡住 |
| 配置热改与工作线程 | `ComModule/ComSettingForm.cs:459-500` 先关闭端口，再替换 `PLCInfo/ComUnits`，没有等待旧线程退出 | 正在执行的 `ComUnit` 与替换动作交错 |
| 日志/事件泄漏 | `ALogHelper` 使用静态事件和 `ObservableCollection`：`Enity/ALogHelper.cs:24-31,51-72,140-150` | 订阅者跨线程更新 UI；卸载时静态事件保留对象 |

## 1.F 现有测试与可运行性

- **解决方案结构**：8 个传统 `.csproj`，没有测试项目。
- **目标框架**：`.NET Framework 4.8`；本机注册表检测到 .NET Framework 4.8（Release 533325）。
- **已有构建产物**：`MESAPP/bin/Debug/MESAPP.exe` 与 `MESAPP.pdb` 时间为 2026-09-24；只能证明历史构建成功。
- **当前源码能否重新构建**：未验证。本轮禁止产生除文档之外的写入，未运行会更新 `bin/obj` 的全量构建。该结论不是“能编译”或“不能编译”的证明。
- **无硬件能否运行全流程**：不能。没有 Simulated 实现；程序启动会连接真实 PLC 端口并将 MES 状态作为在线模式处理。见 `MESAPP/MainForm.cs:284-307,5513-5528`。
- **测试缺口**：无单元测试、集成测试、仿真、性能测试、压力测试、断线注入和 UI 自动化。
- **版本控制风险**：当前目录不是 Git 工作区，无提交基线、分支和可审计回滚点。

---

# 2. 目标架构图与分层职责

## 2.1 目标结构

```text
┌──────────────────────────── WinForms UI Thread ─────────────────────────────┐
│ MainForm / dialogs                                                          │
│   └─ ViewModels: Main / ComSettings / MesSettings / Users / Query / Stats   │
│        ↑ immutable UiSnapshot；>100 ms coalesced frames                     │
│        └─ ICommandSink                                                      │
└───────────────────────────────┬─────────────────────────────────────────────┘
                                │ message / immutable snapshot only
┌───────────────────────────────▼─────────────────────────────────────────────┐
│ Host / Supervisor                                                           │
│ PluginCatalog | FeatureCatalog | SlotRegistry | BlackboardHub | MessageBus   │
│ Watchdog | Metrics | Manifest validation | contract hash validation          │
└───────┬──────────────────┬──────────────────┬──────────────────┬────────────┘
        │ bounded mailbox  │ bounded mailbox  │ bounded mailbox  │ bounded mailbox
┌───────▼────────┐ ┌───────▼────────┐ ┌───────▼────────┐ ┌───────▼────────┐
│ plc.main       │ │ mes.main       │ │ io.main        │ │ persist.main   │
│ single writer  │ │ MES state/     │ │ TCP/device     │ │ files/outbox/  │
│ per PLC        │ │ correlation    │ │ callbacks      │ │ logs/backup    │
└───────┬────────┘ └───────┬────────┘ └───────┬────────┘ └───────┬────────┘
        │                  │                  │                  │
┌───────▼────────┐ ┌───────▼────────┐ ┌───────▼────────┐         │
│ Legacy PLC DLL │ │ HTTP/RabbitMQ  │ │ MYSocket DLL   │         │
│ through adapter│ │ through adapter│ │ through adapter│         │
└────────────────┘ └────────────────┘ └────────────────┘         │
                                                                  │
                         -- feature tasks are mounted, not threads --
┌──────────────────────────── analytics.main ───────────────────────────────┐
│ statistics, query jobs, export jobs; never owns PLC connection             │
└────────────────────────────────────────────────────────────────────────────┘

      Contracts.dll is loaded once by host; plugins reference it, do not copy it.
```

## 2.2 分层职责

| 层 | 职责 | 禁止事项 |
|---|---|---|
| View | 只负责控件布局、绑定和输入事件 | 不引用 `ComModule`、`MesMoudle`、`MysqlMoudle`、`MYSocket`；不直接开线程 |
| ViewModel | 把 `UiSnapshot` 投影为属性，把用户动作转成命令消息 | 不持有驱动实例；不调用 WinForms 控件；不直接读写共享单例 |
| Host/Kernel | 插件目录、契约校验、Worker 生命周期、Slot 记账、路由、监控 | 不在 UI 线程做设备 I/O；不信任插件自清理 |
| Worker | 长期存在的串行执行容器，持有设备所有权和功能状态 | 不因功能增加而新建线程；不在功能内部加锁 |
| Feature/Plugin | 业务规则、状态机和周期任务单元 | 不创建裸线程/Timer、不引用 UI、不直接连接槽外设备 |
| Device Adapter | 封装既有 `PLC.dll`、HTTP、Socket 等 I/O | 不承载业务状态；不直接从回调线程改业务对象 |
| Infrastructure | 原子文件、持久化 outbox、日志、数据库 | 不向 ViewModel 推送回调；不回写 UI 线程 |

---

# 3. Contracts 契约草案

下列内容只定义契约和 DTO 字段，不包含实现。建议新建单一 `MES.Contracts` 程序集，宿主负责加载并向插件提供同一副本。

```csharp
namespace MES.Contracts
{
    public interface IPlugin
    {
        string Id { get; }
        string Version { get; }
        IReadOnlyList<FeatureDescriptor> GetFeatureDescriptors();
        IFeature CreateFeature(string featureId);
        Task OnLoadedAsync(CancellationToken cancellationToken);
        Task OnUnloadingAsync(StopReason reason, CancellationToken cancellationToken);
    }

    public interface IDeviceChannel
    {
        string ChannelId { get; }
        DeviceCapabilities Capabilities { get; }
        Task<ChannelState> OpenAsync(DeviceEndpoint endpoint, CancellationToken cancellationToken);
        Task<DeviceReadResult> ReadAsync(DeviceReadRequest request, CancellationToken cancellationToken);
        Task<DeviceWriteResult> WriteAsync(DeviceWriteRequest request, CancellationToken cancellationToken);
        Task CloseAsync(StopReason reason, CancellationToken cancellationToken);
    }

    public interface IFeature
    {
        FeatureDescriptor Descriptor { get; }
        Task OnMountAsync(IWorkerContext context, CancellationToken cancellationToken);
        Task<MessageHandleResult> OnMessageAsync(
            FeatureMessage message,
            CancellationToken cancellationToken);
        Task OnPrepareStopAsync(StopReason reason, CancellationToken cancellationToken);
        Task OnStopAsync(StopReason reason, CancellationToken cancellationToken);
    }

    public interface IWorkerContext
    {
        string WorkerId { get; }
        long DeliverySequence { get; }
        IBlackboard Blackboard { get; }
        IMessageBus MessageBus { get; }
        FeatureResourceHandle SchedulePeriodic(
            PeriodicWorkDescriptor descriptor,
            Func<CancellationToken, Task> callback);
        FeatureResourceHandle RegisterCleanup(
            ResourceDescriptor descriptor,
            Func<CancellationToken, Task> cleanup);
        FeatureResourceHandle RegisterSubscription(
            SubscriptionDescriptor descriptor,
            Action<BlackboardSnapshot> callback);
        void Post(WorkerMessage message);
    }

    public interface IBlackboard
    {
        void Publish(SnapshotBatch batch);
        BlackboardSnapshot Read(BlackboardQuery query);
    }

    public interface IMessageBus
    {
        Task<EnqueueResult> PublishAsync(
            WorkerMessage message,
            CancellationToken cancellationToken);
    }

    public interface ICommandSink
    {
        Task<CommandReceipt> TrySubmitAsync(
            CommandEnvelope command,
            CancellationToken cancellationToken);
    }

    public interface IFeatureCatalog
    {
        IReadOnlyList<FeatureDescriptor> Snapshot();
        Task<LifecycleResult> RequestMountAsync(string featureId, CancellationToken cancellationToken);
        Task<LifecycleResult> RequestUnmountAsync(
            string featureId,
            StopReason reason,
            CancellationToken cancellationToken);
    }

    public sealed class FeatureDescriptor
    {
        public string Id { get; set; }
        public string Version { get; set; }
        public PluginKind Kind { get; set; }
        public string AssemblyPath { get; set; }
        public string EntryType { get; set; }
        public string ContractVersion { get; set; }
        public string WorkerKey { get; set; }
        public string AffinityKey { get; set; }
        public int MailboxCapacity { get; set; }
        public BackpressurePolicy Backpressure { get; set; }
        public int MaxInFlight { get; set; }
        public TimeSpan MountTimeout { get; set; }
        public TimeSpan PrepareStopTimeout { get; set; }
        public TimeSpan StopTimeout { get; set; }
        public HotUnloadMode HotUnload { get; set; }
        public SafeStateMode SafeState { get; set; }
        public IReadOnlyList<string> Requires { get; set; }
        public IReadOnlyList<string> Capabilities { get; set; }
        public bool ContributesUi { get; set; }
    }

    public enum StopReason
    {
        HostShutdown,
        FeatureUnload,
        Reload,
        Fault,
        DependencyUnavailable,
        CircuitOpen
    }

    public enum PluginKind
    {
        Device,
        Business,
        Ui
    }

    public enum BackpressurePolicy
    {
        RejectNew,
        CoalesceLatest,
        DropOldest,
        PersistThenWait
    }

    public enum HotUnloadMode
    {
        InstanceOnly,
        RestartRequired,
        ProcessOutSwap
    }

    public enum SafeStateMode
    {
        HoldCurrentOutputs,
        FinishInFlightThenHold,
        DisconnectOnly
    }

    public enum SignalQuality
    {
        Unknown,
        Good,
        Stale,
        Bad,
        CommunicationFault
    }

    public sealed class DeviceEndpoint
    {
        public string EndpointId { get; set; }
        public string Protocol { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string LocalBindAddress { get; set; }
        public int ConnectTimeoutMs { get; set; }
        public int RequestTimeoutMs { get; set; }
    }

    public sealed class DeviceCapabilities
    {
        public string Protocol { get; set; }
        public int MaxReadBatchSize { get; set; }
        public int MaxWriteBatchSize { get; set; }
        public bool SupportsAsyncIo { get; set; }
        public bool SupportsReadbackConfirmation { get; set; }
        public IReadOnlyList<string> AddressKinds { get; set; }
    }

    public sealed class ChannelState
    {
        public string ChannelId { get; set; }
        public long Generation { get; set; }
        public string ConnectionState { get; set; }
        public SignalQuality Quality { get; set; }
        public DateTimeOffset ChangedUtc { get; set; }
        public string LastError { get; set; }
    }

    public sealed class DeviceReadRequest
    {
        public string RequestId { get; set; }
        public string Address { get; set; }
        public string DataType { get; set; }
        public string CorrelationId { get; set; }
        public DateTimeOffset DeadlineUtc { get; set; }
    }

    public sealed class DeviceReadResult
    {
        public string RequestId { get; set; }
        public object Value { get; set; }
        public SignalQuality Quality { get; set; }
        public DateTimeOffset TimestampUtc { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public sealed class DeviceWriteRequest
    {
        public string RequestId { get; set; }
        public string Address { get; set; }
        public string DataType { get; set; }
        public object Value { get; set; }
        public string AtomicGroup { get; set; }
        public string CorrelationId { get; set; }
        public int Priority { get; set; }
        public bool MustDeliver { get; set; }
        public DateTimeOffset DeadlineUtc { get; set; }
    }

    public sealed class DeviceWriteResult
    {
        public string RequestId { get; set; }
        public bool Accepted { get; set; }
        public bool Delivered { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public DateTimeOffset CompletedUtc { get; set; }
    }

    public sealed class PeriodicWorkDescriptor
    {
        public string JobId { get; set; }
        public TimeSpan Interval { get; set; }
        public TimeSpan InitialDelay { get; set; }
        public TimeSpan Deadline { get; set; }
        public bool SkipMissedTicks { get; set; }
        public int MaxInFlight { get; set; }
    }

    public sealed class ResourceDescriptor
    {
        public string ResourceId { get; set; }
        public string Kind { get; set; }
        public string OwnerFeatureId { get; set; }
        public TimeSpan ReleaseTimeout { get; set; }
    }

    public sealed class SubscriptionDescriptor
    {
        public string SubscriptionId { get; set; }
        public string KeyPattern { get; set; }
        public TimeSpan CoalesceWindow { get; set; }
        public bool IncludeCurrentSnapshot { get; set; }
    }

    public sealed class BlackboardQuery
    {
        public IReadOnlyList<string> Keys { get; set; }
        public string KeyPrefix { get; set; }
        public long MinimumSequence { get; set; }
    }

    public sealed class BlackboardSnapshot
    {
        public long Sequence { get; set; }
        public DateTimeOffset CapturedUtc { get; set; }
        public IReadOnlyList<ValueSnapshot<object>> Values { get; set; }
        public bool IsComplete { get; set; }
    }

    public sealed class MessageHandleResult
    {
        public bool Completed { get; set; }
        public bool Rejected { get; set; }
        public string Reason { get; set; }
    }

    public sealed class LifecycleResult
    {
        public string FeatureId { get; set; }
        public string State { get; set; }
        public string CorrelationId { get; set; }
        public string Reason { get; set; }
    }

    public sealed class FeatureResourceHandle
    {
        public string ResourceId { get; set; }
        public string FeatureId { get; set; }
        public long WorkerGeneration { get; set; }
    }

    public sealed class ValueSnapshot<T>
    {
        public string Key { get; set; }
        public T Value { get; set; }
        public DateTimeOffset TimestampUtc { get; set; }
        public long MonotonicSequence { get; set; }
        public SignalQuality Quality { get; set; }
        public string SourceFeatureId { get; set; }
    }

    public sealed class SnapshotBatch
    {
        public string WorkerId { get; set; }
        public long BatchSequence { get; set; }
        public IReadOnlyList<object> Values { get; set; }
    }

    public sealed class WorkerMessage
    {
        public string MessageId { get; set; }
        public string TargetWorker { get; set; }
        public string TargetFeatureId { get; set; }
        public string MessageType { get; set; }
        public string CorrelationId { get; set; }
        public long Sequence { get; set; }
        public DateTimeOffset DeadlineUtc { get; set; }
        public object Payload { get; set; }
    }

    public sealed class CommandEnvelope
    {
        public string CommandId { get; set; }
        public string CommandType { get; set; }
        public string TargetWorker { get; set; }
        public string TargetFeatureId { get; set; }
        public string CorrelationId { get; set; }
        public DateTimeOffset IssuedUtc { get; set; }
        public DateTimeOffset DeadlineUtc { get; set; }
        public object Payload { get; set; }
    }

    public sealed class CommandReceipt
    {
        public bool Accepted { get; set; }
        public string CommandId { get; set; }
        public string RejectReason { get; set; }
        public long QueueSequence { get; set; }
    }

    public sealed class EnqueueResult
    {
        public bool Accepted { get; set; }
        public bool Coalesced { get; set; }
        public string RejectReason { get; set; }
    }
}
```

## 3.1 接口线程亲和性

| 接口 | 允许调用线程 | 回调/续体落点 | 约定 |
|---|---|---|---|
| `IPlugin` | 宿主装载线程；`OnUnloadingAsync` 仅在目标功能全部停止后 | 宿主装载/协调线程 | 不创建线程、不订阅 UI；插件工厂和元数据必须幂等 |
| `IDeviceChannel.Open/Read/Write/CloseAsync` | 仅其所有者 Worker 线程 | 底层 I/O 可在 IOCP 执行，但结果只能作为完成消息回到所有者 Worker | 一个物理端点只能有一个活动通道实例；其他 Worker 不得调用 |
| `IFeature.OnMount/OnPrepareStop/OnStop` | 其绑定 Worker 线程 | 同上 | 资源操作必须通过 `IWorkerContext` 登记 |
| `IFeature.OnMessageAsync` | 其绑定 Worker 线程 | 异步完成通过 `WorkerMessage` 回来 | 同一功能的消息串行，不依赖功能内锁 |
| `IWorkerContext` | 仅绑定 Worker 线程 | `SchedulePeriodic`/订阅回调都投递到该 Worker | 不能在别的线程直接触发功能状态修改 |
| `IBlackboard.Publish` | 对应 Worker 线程 | 不回调插件 | 只有持有该 key 写租约的功能可发布 |
| `IBlackboard.Read` | 任意线程 | 立即返回不可变快照 | 不得返回内部可变集合 |
| `IMessageBus.PublishAsync` | 任意线程 | 目标 Worker 的队列 | 非阻塞；队列满时返回明确结果，不直接回调 |
| `ICommandSink.TrySubmitAsync` | UI 或宿主线程 | 目标 Worker | 只表示“入队成功/拒绝”，不等待设备执行完成 |
| `IFeatureCatalog` | 宿主协调线程；只读快照可供 UI | 生命周期请求转为控制消息 | 插件不得直接修改 Catalog |

DTO 发布后应视为不可变；列表必须复制，禁止把 `MesParam`、`DataGridView`、WinForms 控件或设备对象穿过消息总线。

---

# 4. 执行模型设计

## 4.1 路线比较

| 路线 | 核心机制 | 优点 | 缺点 | 估算 |
|---|---|---|---|---|
| 自研轻量 Actor（推荐） | 每 Worker 一个长期线程 + BCL 有界 `BlockingCollection`/等价队列；显式周期调度、完成消息、Slot 记账 | 无新增运行时框架；生命周期、drain、背压和插件卸载语义完全可控；最容易按现有设备逐步迁移 | 需自己写并严格测试调度、取消、完成消息和故障隔离 | 12～18 人日核心运行时 |
| TPL Dataflow | 每 Worker 一个串行 `ActionBlock`，有界容量 | API 成熟、背压和完成传播现成 | 需新增 NuGet；链接块/续体容易重新落到线程池；卸载、超时和按 generation 隔离仍需自建；运行时黑盒度更高 | 8～12 人日核心，另加依赖和运维成本 |
| Akka.NET / 等价 Actor 框架 | ActorSystem + Mailbox + Supervision | 监督树、消息模型成熟，未来可分布式 | 对单机 WinForms 迁移过重；引入新运行时、配置、调试和团队学习成本；现有同步驱动仍需适配 | 18～30 人日及以上 |

**推荐：自研轻量 Actor。** 不是重写业务，而是只自研约 5 个运行时部件：有界邮箱、单线程泵、周期调度、Slot 资源账本、完成消息桥。首期不引入 Dataflow/Akka，也不升级 .NET。

## 4.2 Worker 事件循环

```text
Running:
  timeout = min(下个周期任务截止时间, 停机/健康检查截止时间)
  message = mailbox.TryTake(timeout)
  if message != null:
      handle message on owner thread
  run due periodic jobs once; missed ticks are counted and skipped, never replayed as a storm
  publish one coalesced SnapshotBatch

Mount:
  queued as message -> create feature slot -> OnMount -> register tasks/resources -> Running

Unmount:
  queued as message -> PrepareStop -> Stop -> revoke slots -> Stopped
```

### 周期任务

- 周期调度由宿主完成，使用单调时钟；一个任务同时最多一个在飞实例。
- 如果业务耗时超过周期，记录 `SkippedTicks` 并跳过积压的周期，不在下一轮连续补跑。
- 当前 250 ms 只能作为初始值；必须用真实读写次数和现场抓包校准，单独记录一次“整批 PLC 交换”的最坏耗时。

### async 续体回到本线程

不能在 Worker 循环中直接 `await` 后继续修改设备状态，因为这会把后续代码恢复到线程池线程。推荐模式：

1. Worker 线程把不可变请求交给异步 I/O。
2. I/O 完成线程只构造 `IoCompleted` 完成消息并投回同一 Worker 队列。
3. Worker 线程再修改设备状态、黑板和功能状态机。

这样单写者不依赖“巧合的 SynchronizationContext”，也不需要在功能内部加锁。

### 在飞任务和优雅 drain

- 每个功能记录 `InFlightCount`：已开始且尚未处理完成消息的操作。
- `PrepareStop` 后拒绝新业务命令，但允许健康、停止和必要的完成消息。
- `Stop` 最多等待配置的 drain 截止时间；超时后取消 token，并发布故障事件。
- 如果插件忽略取消且不返回，宿主将该功能隔离；进程内无法安全强杀时，只能把该插件放入可被整进程终止的隔离边界。

### 有界队列与背压

| 消息类型 | 默认策略 | 满队列行为 |
|---|---|---|
| Tag/状态/UI 快照 | `CoalesceLatest` | 仅保留最新值，记录 `DroppedUpdates` |
| PLC 非关键结果写 | `RejectNew` 或按 `(address, purpose)` 合并 | 返回拒绝并告警，不能静默丢弃 |
| PLC 必须送达的握手 | `RejectNew` + 高优先级槽 | 进入降级，不再发起新生产事务 |
| 报警/审计/业务事件 | `PersistThenWait` | 先原子落盘，内存队列满后拒绝新工作，不丢历史 |
| 内部诊断 | `DropOldest` | 限容量，记录丢弃计数 |

## 4.3 异常隔离与熔断

- 每条消息在 Worker 边界捕获异常，记录 `FeatureId/MessageId/CorrelationId`。
- 默认熔断阈值建议：30 秒窗口连续 5 次失败；冷却 30 秒；半开只放行 1 次。
- 设备通讯故障：通道进入 `Degraded`，停止新业务写入，保留健康/停止消息。
- MES 故障：记录持久 outbox；对必须同步判定的请求按产品策略返回超时/拒绝，而不是假定成功。
- 熔断不杀 Worker；只隔离功能。若功能持有设备写租约，先进入安全态。

---

# 5. 线程/Actor 规划表

## 5.1 重构前

当前正常运行的长期后台线程约为 9 个：

1. `ALogHelper` 日志写线程。
2. `Logger.Data` 文件写线程。
3. `Logger.Log` 周期日志线程（首次周期日志后启动）。
4. `EndPort_Signal` 监控线程。
5. `EndPort_Mes` 监控线程。
6. 订单监控线程。
7. 总监控线程。
8. 统计线程。
9. MES 监控线程。

条件增加线程：图片上传、离线补传、统计显示各 1 个；临时任务还可能增加替换、备份、导出、参数下发、Ping/文件搜索线程。功能或 UI 操作增长时会继续增加线程数。

## 5.2 重构后

| Worker | 数量 | 职责 | 节拍/触发 | 亲和键 |
|---|---:|---|---|---|
| `plc.main` | 1 | 唯一 PLC 连接；批量读、写合并、重连、握手和信号快照 | 250 ms 轮询 + 命令/完成消息 | `device:plc-01` |
| `mes.main` | 1 | MES 业务状态机、请求关联、超时、重试、结果回写编排 | 事件驱动；状态上传按配置节拍 | `external:mes-main` |
| `io.main` | 1 | TCP 服务回调转消息、外部客户端命令路由 | 事件驱动 | `io:tcp-server-8080` |
| `persist.main` | 1 | 原子文件、outbox、日志、图片/参数文件、备份 | 事件驱动；文件扫描低频 | `storage:data-root` |
| `analytics.main` | 1 | 统计、查询、导出、报表计算 | 事件驱动 + 低频保存 | `analytics:line-CDE` |

UI 线程保持 WinForms 原始单线程。上述 5 个 Worker 是固定容量；增加扫描类型、上下机类型、报表等功能只增加 Slot/消息类型，不增加线程。增加一个独立物理设备时按设备新增设备 Worker，这属于设备拓扑变化，不是功能数量变化。

【假设】第三方 `MYSocket` 或 `PLC.dll` 内部若创建自己的传输线程，不能在源码层消除；必须登记其固定数量并确认它不随功能数量增长。目标线程数是“5 个应用 Worker + 受控第三方传输线程”，不是虚假宣称绝对只有 5 个 OS 线程。

---

# 6. 设备通道设计

## 6.1 单写者与设备所有权

- `plc.main` 是当前唯一 PLC 端点 `192.168.3.100:44818` 的写所有者。
- `Com_Signal`、`Com_Mes` 改为同一通道上的逻辑分区；逻辑功能通过 `AffinityKey` 分配，不各自创建 `BaseCom`。
- 通道句柄、连接、重连、写队列和写确认都属于 Worker；业务功能只发送带优先级和地址原子的写请求。
- 连接代次 `GenerationId` 随每次重连递增；旧代次回调一律丢弃，防止重连后的迟到结果污染新状态。

## 6.2 采集与业务解耦

- PLC Worker 只发布 `TagSnapshot`、`SignalSnapshot` 和边缘事件，不直接调用 MES 或 UI。
- 扫码/信号业务 Feature 订阅快照和事件，产生 `MESRequest` 消息。
- MES 线程完成校验后，产生 `PlcResultWrite` 回到 PLC Worker；PLC Worker 串行写回同一个连接。
- 状态数据写入 Blackboard，包含 `TimestampUtc`、`MonotonicSequence`、`Quality`、`Source`。
- UI 只读快照，不读取 `ComUnit`、`MesParam` 或 PLC 客户端。

## 6.3 写请求排队与合并

| 请求类别 | 队列 | 合并规则 |
|---|---|---|
| 重复设置点 | 有界写队列 | 同一地址、同一原子组、无不同触发号时可合并为最新值 |
| 状态/心跳 | 有界写队列 | 可合并最新，过期值丢弃 |
| 握手结果 | 高优先级有界队列 | 以 `CorrelationId` 去重；不可跨不同扫码事务合并 |
| 必须成功的业务结果 | 持久 outbox + 有界发送队列 | 记录送达状态；失败不删除 |
| 读请求 | 周期计划 | 同地址同代次只有一个在飞读 |

任何队列满都不能无限等待 UI 或 PLC 线程；调用方必须拿到 `Accepted/Rejected/Coalesced`。

## 6.4 断线、超时与重连

- 状态机：`Disconnected -> Connecting -> Handshaking -> Ready -> Degraded -> Disconnected`。
- 重连采用指数退避加抖动；当前 200 ms 重连间隔作为下限参考，不继续用“每 200 ms 同步重连”的忙循环。
- 每次读写带 `DeadlineUtc`；过期的写请求不得在恢复后无提示地补发。
- 重连后先做健康检查、地址校验和 PLC 状态同步，再发布 `Good` 质量码。
- 所有重连事件进入审计黑盒/日志，记录代次、耗时和失败原因。

## 6.5 MES 断网重传与持久化

建议采用本地持久 outbox，不新增数据库依赖：

1. 请求先序列化为不可变记录，写入 `*.tmp`。
2. `Flush` 后原子重命名为 `pending/{messageId}.json`；这一步完成后才向业务确认“已接收”。
3. 发送成功后记录服务端 `resultCode` 和响应摘要，再移动到 `done`；失败保留 `pending` 并按指数退避。
4. 使用稳定 `transId`/`messageId`，服务端必须支持幂等；不能使用当前共享 `Random` 生成交易号。
5. 重试次数、最大待办数/字节数有明确上限；超限时告警并停止新的可延迟上报，不静默覆盖历史。
6. 当前仅进站/出站有 XML 文件逻辑，见 `MESAPP/MainForm.cs:4412,4540`；目标要覆盖设备状态、报警、上下料、上下机、过程参数和图片上传结果。

---

# 7. 功能插件与装配

## 7.1 Manifest/配置示例

```json
{
  "schemaVersion": 1,
  "host": {
    "contractVersion": "1.0",
    "contractPath": "Contracts/MES.Contracts.dll"
  },
  "plugins": [
    {
      "id": "driver.omron.eip",
      "version": "1.0.0",
      "kind": "Device",
      "assembly": "plugins/driver.omron.eip/1.0.0/Driver.OmronEip.dll",
      "entryType": "Driver.OmronEip.OmronEipPlugin",
      "contractVersion": "1.0",
      "workerKey": "plc.main",
      "affinityKey": "device:plc-01",
      "mailbox": { "capacity": 256, "fullPolicy": "RejectNew" },
      "maxInFlight": 1,
      "hotUnload": "RestartRequired",
      "safeState": "FinishInFlightThenHold",
      "timeoutsMs": {
        "mount": 3000,
        "prepareStop": 1000,
        "stop": 3000
      }
    },
    {
      "id": "feature.scan-flow",
      "version": "1.0.0",
      "kind": "Business",
      "assembly": "plugins/feature.scan-flow/1.0.0/Feature.ScanFlow.dll",
      "entryType": "Feature.ScanFlow.ScanFlowPlugin",
      "contractVersion": "1.0",
      "workerKey": "mes.main",
      "affinityKey": "station:C,D,E",
      "mailbox": { "capacity": 256, "fullPolicy": "PersistThenWait" },
      "maxInFlight": 8,
      "hotUnload": "InstanceOnly",
      "safeState": "FinishInFlightThenHold",
      "requires": [ "driver.omron.eip", "contracts.1.0" ],
      "capabilities": [ "scan-signal", "mes-traceability" ],
      "timeoutsMs": {
        "mount": 3000,
        "prepareStop": 2000,
        "stop": 3000
      },
      "ui": { "contributes": false }
    }
  ]
}
```

## 7.2 Mount 完整时序

1. Host 读取 manifest，校验 JSON schema、契约版本、DLL 哈希、签名/白名单和依赖图。
2. Host 为目标 Worker 建立 `PendingMount` 消息；不在 UI 线程创建设备连接。
3. Worker 在该代次创建 Slot，登记未来的周期任务、订阅、Timer 等价物、黑板 partition 和句柄。
4. Worker 调用 `IFeature.OnMountAsync`；功能只能通过 `IWorkerContext` 申请资源。
5. 若依赖的设备通道尚未 Ready，功能进入 `WaitingDependency`，不计为 Running，不接收生产命令。
6. 挂载成功后发布 `MountCommitted` 和 `FeatureState=Running`。
7. 若抛异常、超时或依赖失败：Host 取消剩余资源，执行 `PrepareStop -> Stop` 回滚，并把功能标记 `Faulted/Quarantined`；已有版本继续运行，绝不先删除旧版本。

## 7.3 Unmount 完整时序

1. Host 将描述符置为 `PrepareStopping`，向目标 Worker 投递 `UnmountRequested`；从此刻起拒绝该功能的新业务命令。
2. Worker 执行功能任务后处理该消息；同功能内天然串行，不杀线程。
3. `OnPrepareStopAsync`：停止新周期任务、取消握手、允许已发出的结果在截止时间内完成；发布降级快照。
4. `OnStopAsync`：按 Slot 逆序释放订阅、周期任务、黑板写租约、Socket/文件/句柄、UI contribution。
5. Host 撤销该功能的所有消息类型和路由，递增 generation，迟到回调直接丢弃。
6. 仅当 manifest 允许且隔离边界安全时才卸载程序集；当前默认仅卸载实例，DLL 版本替换需重启或进程外换进程。
7. 发布 `FeatureState=Stopped`；若超时则 `Quarantined`，阻止再次挂载同一功能，并告警。

失败与超时分支：

- **Mount 失败**：回滚 Slot；不改变现役版本。
- **Mount 超时**：取消 token，Worker 继续处理高优先级停止消息；功能不得加入 Catalog。
- **PrepareStop 失败**：停止接受写入，进入配置安全态；超过截止时间由宿主告警并隔离。
- **Stop 超时**：不能强杀 Worker 线程；不提供“强行卸载成功”的假象。需要真隔离时仅终止进程外插件。
- **依赖缺失/版本不兼容**：拒绝挂载，保留原功能，不启动半套插件。

## 7.4 安全态

- `plc.main`：停止新业务命令；已交付的 PLC 结果握手可在短截止时间内完成；禁止无依据地清零物理输出。
- `mes.main`：停止拉取新任务；未完成请求保留为可重放 outbox；UI 显示 `MES离线/降级`。
- `io.main`：停止接受新的外部业务命令；健康/停止消息仍可进入。
- `persist.main`：完成当前文件原子提交或回滚；不接受新的非核心历史数据。
- `analytics.main`：终止可重算任务；不能把未完成报表当成功。
- 物理安全始终由 PLC 联锁负责；宿主只执行配置化逻辑安全态。

禁止运行期卸载：Host/Kernel、Contracts、Blackboard、命令路由、审计持久化核心、持有 PLC 物理连接的设备通道、仍被其他功能依赖的 MES outbox。它们的升级必须切换到新进程或维护窗口。

---

# 8. MVVM 接线方案

## 8.1 现有窗体逐项改法

| 现有位置 | 目标 ViewModel | 只依赖的抽象 | 保留的 UI 职责 |
|---|---|---|---|
| `MESAPP/MainForm.cs` 主状态/扫码/上料区 | `MainViewModel` | `IBlackboardReader`、`ICommandSink`、`IFeatureCatalog` | 控件绑定、窗口生命周期 |
| `ComModule/ComSettingForm.cs` | `ComSettingsViewModel` | 配置查询/变更命令契约 | 属性网格、校验提示 |
| `MESAPP/MainForm.cs` 的 MES 参数区 | `MesSettingsViewModel` | MES 配置契约 | 表单显示与用户输入 |
| `LoginModule` 相关 UI | `UserSessionViewModel` | 登录命令、权限状态快照 | 登录对话框 |
| 统计/查询/导出 | `StatisticsViewModel`、`ProductionQueryViewModel` | 查询命令、分页快照 | 表格、分页控件 |
| `BatteryNGCodeSetForm`、`IAddrSetForm` | 对应编辑 ViewModel 或 DTO editor | 配置/NG 码仓储抽象 | PropertyGrid/DataGridView |

迁移原则：先建立 `MainViewModel` 的只读快照链，再逐个搬迁命令；不一开始重写 `MainForm.Designer.cs`。设计器保持可用，CodeBehind 只做 `InitializeComponent`、绑定和生命周期。

## 8.2 数据节流合帧

- Tick 级状态默认每 100 ms 合并一次；只在值或质量发生变化时发属性通知。
- 连续扫码/通讯日志按最多 4～10 Hz 批量追加；表格一次 `Rows.AddRange`，不要逐单元格 `Invoke`。
- 每条数据带 `TimestampUtc`、`Sequence`、`Quality`；过期或乱序值不得覆盖较新快照。
- UI 线程只执行短时投影，超时任务移到 `analytics.main`，禁止在 UI 线程做同步 HTTP、文件扫描或数据库查询。

## 8.3 命令路由

```text
Button.Click
  -> ViewModel async command
  -> ICommandSink.TrySubmitAsync(CommandEnvelope)
  -> bounded mailbox(target Worker)
  -> Feature handles message
  -> result / quality / correlationId to Blackboard
  -> UiSnapshotPump -> ViewModel property notification
```

`TrySubmitAsync` 返回入队结果，不等待 PLC/MES 工作完成；ViewModel 用 `CorrelationId` 跟踪按钮的 Pending/成功/失败状态。

## 8.4 插件是否携带 UI

- 首期业务插件默认不携带 WinForms 控件，只贡献 DTO、命令和 ViewModel 描述；UI 壳由宿主负责。
- 需要额外页面时，使用独立的可选 UI 契约（而不是让业务插件直接操作 `MainForm` 或 `Dispatcher`）：

```csharp
public interface IUiContribution
{
    UiViewDescriptor Describe();
    object CreateViewModel(IServiceProvider hostServices);
}
```

- UI 控件必须在 UI 线程创建；插件不持有长期 Dispatcher、Control 或 Form 引用。
- 卸载 UI 插件时，先取消 ViewModel 命令、解除弱订阅，再销毁控件；程序集卸载前必须证明不存在静态事件和控件句柄根。

---

# 9. 插件加载与隔离方案

| 方案 | 优点 | 缺点 | 适用 |
|---|---|---|---|
| 进程内默认 AppDomain | 改动最小；UI 和 DTO 直连简单 | 插件 DLL 通常无法卸载；静态事件、Timer、线程、P/Invoke、第三方句柄会永久保留；进程崩溃也不隔离 | 首期功能装配，DLL 替换重启 |
| 子 AppDomain | .NET Framework 可卸载隔离域；可做代理 | WinForms UI 跨域复杂；原生驱动和静态回调仍可能泄漏；序列化/代理成本高 | 纯托管、无原生状态的小插件【不推荐为首选】 |
| 进程外设备/功能进程 + IPC | 可终止进程实现真正热替换；隔离原生 SDK/崩溃；句柄随进程释放 | 需要 IPC、版本协议、健康检查、序列化和部署管理；调试更复杂 | 必须在线替换 DLL、原生/不稳定驱动、安全隔离 |

**推荐路径**：

1. 先做同进程、实例级 Mount/Unmount；这是第一阶段和后续业务功能插件的主路径。
2. `PLC.dll`、`MYSocket` 等含第三方/潜在原生状态的驱动保持宿主进程常驻，替换版本要求重启。
3. 若“运行时热插拔”确认为必须替换 DLL，则只把该设备驱动和其直接业务 Feature 放入 `DeviceHost.exe` 子进程；主宿主通过命名管道传递 `IDeviceChannel` 语义消息。

热卸载硬约束：

- 默认 AppDomain 中的程序集不能真正卸载。
- 任何静态事件、`AppDomain.AssemblyResolve`、WinForms 控件、`SynchronizationContext`、续体、Timer、线程、P/Invoke delegate 都可能保根插件程序集。
- 第三方库若创建后台线程或 DHCP/内存回调，AppDomain 卸载不保证释放。
- 4.8 的 `BinaryFormatter` 和 `[Serializable]` `ComUnit` 会绑定类型标识；没有兼容迁移策略时，跨代次/跨进程重放容易类型不匹配。

---

# 10. 迁移路线图（绞杀者模式）

所有阶段必须保留旧路径；同一时间只允许一个设备所有者。配置开关控制新旧路由，禁止两个路径同时打开真实 PLC 连接。每个阶段先记录基线、后切流量。

## 阶段 1：最小可运行骨架（walking skeleton）

**目标**：证明“1 个仿真通道 + 1 个 Worker + 1 个真实功能 + 1 个 ViewModel”能无硬件闭环，而不是先写完所有接口。

**要改的具体文件/类**

- `MESAPP/Program.cs`：增加运行时启动开关，默认 legacy。
- `MESAPP/MainForm.cs`：仅增加一个隐藏/只读 `HeartbeatViewModel` 绑定入口，不移动现有业务。
- `MESAPP/MESAPP.csproj`：引用 Contracts/Runtime/Simulation 项目。

**新增文件（仅列入后续实现计划）**

- `Runtime.Contracts/Contracts.cs`
- `Runtime.Core/WorkerRuntime.cs`
- `Runtime.Simulation/SimulatedPlcChannel.cs`
- `Runtime.Plugins.Heartbeat/HeartbeatFeature.cs`
- `MESAPP/ViewModels/HeartbeatViewModel.cs`
- `MESAPP/Ui/HeartbeatSnapshotPump.cs`
- `Tests/Runtime.WalkingSkeleton.Tests/`

**验收标准**

- 无任何 PLC/MES 硬件时，心跳状态能从仿真通道进入黑板，再更新 ViewModel；UI 命令能把写请求投回 Worker。
- 进程内新增线程数恰好增加 1 个 Worker（不含 UI）；10,000 次消息不创建每消息线程。
- 配置 `runtime.mode=legacy` 时旧启动路径行为不变。
- 退出无未处理线程、无后台 `MessageBox`；旧源码不被删除。

**回滚方式**：`runtime.mode` 保持 `legacy`；新项目不参与旧路径。

**预估**：5～8 人日。

## 阶段 2：运行时不变量与测试基座

**目标**：把有界邮箱、周期调度、Slot 记账、Blackboard、完成消息、异常隔离和指标做成可重复验证的核心。

**要改的具体文件/类**

- `Runtime.Core/*`：补全 `WorkerRuntime`、`BoundedMailbox`、`PeriodicScheduler`、`SlotRegistry`、`BlackboardHub`、`CommandSink`、`CircuitBreaker`。
- `Runtime.Contracts/*`：锁定 v1 契约，加入契约哈希和兼容性校验。
- `MESAPP/MainForm.cs`：只增加运行时指标/健康快照入口，不接入业务写入。

**新增文件**

- `Runtime.Core/WorkerRuntime.cs`
- `Runtime.Core/BoundedMailbox.cs`
- `Runtime.Core/PeriodicScheduler.cs`
- `Runtime.Core/SlotRegistry.cs`
- `Runtime.Core/BlackboardHub.cs`
- `Runtime.Core/CircuitBreaker.cs`
- `Runtime.Core/IoCompletionBridge.cs`
- `Tests/Runtime.Invariants.Tests/`

**验收标准**

- 队列满、长时间 I/O、异常、取消、drain、过期消息和旧代次消息均有自动化测试。
- 功能代码内不出现自行创建的 `Thread`、`Timer` 或后台任务；宿主指标可证明 Slot 数量回收。
- 任何 await 前后状态修改均由 Worker 完成消息承接；锁不跨 I/O。

**回滚方式**：只停用 runtime 开关；旧路径完全未变。

**预估**：7～10 人日。

## 阶段 3：既有驱动 Adapter 化与单 PLC 所有者

**目标**：先用 Adapter 包住现有 `PLC.dll`/`BaseCom`，不重写驱动；把两个逻辑端口收敛到一个物理连接和一个 Worker。

**要改的具体文件/类**

- `ComModule/EndPort.cs`、`ComModule/EndPort_Signal.cs`、`ComModule/EndPort_Mes.cs`：增加 legacy adapter 接口或旁路装载，不在第一阶段直接删除。
- `MESAPP/MainForm.cs:284-307`：通过开关选择旧的双端口或新的 `plc.main`。
- `ComModule/ComUnit*.cs`：先包一层 `LegacyComUnitFeatureAdapter`，继续调用现有 `Execute/Write` 逻辑。

**新增文件**

- `Runtime.Devices.Legacy/LegacyBaseComChannelAdapter.cs`
- `Runtime.Devices.Legacy/LegacyComUnitFeatureAdapter.cs`
- `Runtime.Devices/LegacyPlcEndpointResolver.cs`
- `Runtime.Core/DeviceOwnerLease.cs`
- `Tests/Runtime.PlcAdapter.Tests/`

**验收标准**

- 配置模式 `comm.owner=legacy` 与 `comm.owner=plc.main` 只能二选一。
- 新路径下对 44818 只有一个活动连接；当前 Signal/Mes 两类逻辑单元仍可映射到逻辑分区。
- 断线/重连、超时、读写顺序和旧路径抓包对比通过；任何写操作只有一个 `GenerationId`。
- 真实硬件冒烟只允许阶段验收窗口执行，不影响回归回滚。

**回滚方式**：配置切回 `legacy`，旧 `EndPort_Signal/EndPort_Mes` 保持原类。

**预估**：7～12 人日。

## 阶段 4：扫码、上机、下料、权限与基础设备功能迁移

**目标**：把 `MainForm.MonitorFunc`/`MesMonitorFunc` 和 `ComUnit_*` 中可识别的业务状态机迁为 Feature；仍复用旧地址/配置和旧 PLC 读写适配器。

**要改的具体文件/类**

- `MESAPP/MainForm.cs`：按 Feature 开关委托扫码、权限、上下料、状态和报警分支。
- `ComModule/ComUnit_AcqSignal.cs`、`ComModule/ComUnit_ScanSignal.cs`、`ComModule/ComUnit_CompInstall.cs`、`ComModule/ComUnit_CompRemoval.cs`、`ComModule/ComUnit_LimitVerify.cs`、`ComModule/ComUnit_UnloadReport.cs`、`ComModule/ComUnit_EquipState.cs`：保留兼容包装，业务状态从 UI 搬出。

**新增文件**

- `Features.ScanFlow/ScanFlowFeature.cs`
- `Features.MaterialFlow/MaterialInstallRemovalFeature.cs`
- `Features.Traceability/UnloadAndCodeFeature.cs`
- `Features.Access/AccessDecisionFeature.cs`
- `Features.Equipment/EquipmentStateFeature.cs`
- `Features.MessageAdapters/LegacyEventAdapter.cs`

**验收标准**

- 用仿真通道回放扫码、上机、下机和权限事件；结果状态在 Blackboard 中可追踪。
- 旧业务与 Feature 路径逐项对比同一回放输入；不打开双 PLC。
- Worker 数不随 Feature 数变化；每项功能只有 Slot、消息和状态，不新增线程。
- `MainForm` 中对应按钮/事件不再直接持有 `EndPort` 或 `ComUnit`。

**回滚方式**：每项 `features.<id>.mode=legacy|new` 独立开关；旧 handler 保留。

**预估**：12～18 人日。

## 阶段 5：MES outbox、原子持久化与断线重传

**目标**：把同步 HTTP、离线 XML、日志队列和图片上传从 UI/监控线程移到 `mes.main` + `persist.main`，建立可验证的送达语义。

**要改的具体文件/类**

- `MesMoudle/MesInterface.cs`、`MesMoudle/HttpUtil.cs`：保留公开调用兼容层，内部改为可取消 transport + 结果码。
- `MESAPP/MainForm.cs`：下线 `OfflineDataUploadFunc`/`UploadPictrueFunc` 的直接线程路径，改为 Feature 开关。
- `Enity/ALogHelper.cs`、`LogModule/Logger_Data.cs`：有界内存队列、停止信号、写失败状态。
- `Enity/ExtensionHelper.cs`：配置/XML 原子替换，禁止直接截断目标文件。

**新增文件**

- `Infrastructure.Mes/HttpMesTransport.cs`
- `Infrastructure.Mes/DurableOutbox.cs`
- `Infrastructure.Storage/AtomicFileStore.cs`
- `Features.Mes/MesWorkflowFeature.cs`
- `Features.Media/ImageUploadFeature.cs`
- `Tests/Outbox.Reliability.Tests/`

**验收标准**

- 模拟 5xx、超时、断网、进程重启和重复请求，所有关键消息可恢复且不会重复产生业务副作用。
- 只有服务端确认成功才移出 pending；不再在 `MESAPP/MainForm.cs:4613,4637` 式无条件删除。
- HTTP 超时、重试、熔断和最大待办限制可在配置中设置；UI 不因 15 秒请求卡住。
- 配置保存采用临时文件 + flush + 原子替换；断电注入后无半文件。

**回滚方式**：`mes.transport=legacy`、`outbox.enabled=false`；旧离线文件仍可读取，不能双发同一业务事件。

**预估**：9～14 人日。

## 阶段 6：MVVM 渐进接线

**目标**：逐个把 `MainForm`、配置窗体、查询/统计页改为 ViewModel + Snapshot；保留仍处于 legacy 的功能 handler。

**要改的具体文件/类**

- `MESAPP/MainForm.cs`：拆分主状态、扫码显示、MES 参数、统计/查询命令。
- `ComModule/ComSettingForm.cs`：替换为 `ComSettingsViewModel`。
- `MESAPP/BatteryNGCodeSetForm.cs`、`MESAPP/IAddrSetForm.cs`：只保留视图绑定、校验和 DTO 提交。

**新增文件**

- `MESAPP/ViewModels/MainViewModel.cs`
- `MESAPP/ViewModels/ComSettingsViewModel.cs`
- `MESAPP/ViewModels/MesSettingsViewModel.cs`
- `MESAPP/ViewModels/StatisticsViewModel.cs`
- `MESAPP/ViewModels/ProductionQueryViewModel.cs`
- `MESAPP/Ui/UiSnapshotPump.cs`
- `MESAPP/Ui/CommandBindings.cs`
- `Tests/Ui.Projection.Tests/`

**验收标准**

- ViewModel 项目/命名空间不引用 `ComModule`、`MesMoudle`、`MysqlMoudle`、`MYSocket`。
- UI 更新不超过 10 Hz 且只更新变化值；禁止后台线程直接 `.Text/.Rows`。
- 旧页面与新 ViewModel 可逐页切换；关闭页面不遗留事件订阅。
- 通过 100 Hz 模拟状态压力测试，记录 UI 主线程无长时间阻塞。

**回滚方式**：按页面 `ui.<page>.mode=legacy|mvvm` 开关；保留原 handler。

**预估**：10～16 人日。

## 阶段 7：插件 Catalog、Manifest 与按需热装配

**目标**：实现统一加载/挂载/卸载和资源账本；根据最终热插拔要求选择同进程实例级或进程外驱动。

**要改的具体文件/类**

- `MESAPP/Program.cs`：启动 Host、读取 manifest、注册默认插件。
- `MESAPP/MESAPP.csproj`：Contracts 单副本、Plugins 目录复制规则、去掉新插件直接嵌入逻辑。
- `MESAPP/MainForm.cs`：只通过 Catalog 查询/显示装配状态。

**新增文件**

- `Runtime.Host/PluginCatalog.cs`
- `Runtime.Host/ManifestLoader.cs`
- `Runtime.Host/ContractValidator.cs`
- `Runtime.Host/UnloadCoordinator.cs`
- `Runtime.Plugins/*` 兼容插件
- `DeviceHost/DeviceHost.csproj`（仅当决定必须真正热替换）
- `Tests/Plugin.Lifecycle.Tests/`

**验收标准**

- 同一功能反复 Mount/Unmount 1000 次，Slot、订阅、任务、句柄、弱引用和消息队列计数回到基线。
- 挂载错误、依赖缺失、超时、功能抛异常不会杀宿主。
- `Contracts.dll` 只有宿主一份；插件版本与契约不匹配时拒绝装配。
- 若选择 `ProcessOutSwap`，可在不重启主 UI 的情况下替换并重启子进程；否则明确以进程重启作为 DLL 替换验收。

**回滚方式**：`plugins.enabled=false` 回到静态装配；旧 DLL/目录保留。

**预估**：8～14 人日；若增加进程外设备宿主，再增加 5～8 人日。

## 阶段 8：旧路径下线与稳定性收口

**目标**：在双跑数据、现场回归和压力测试稳定后，移除旧线程路径、旧 UI 直连和失效的 `Thread.Abort` 类强制终止；保留安全回退包。

**要改的具体文件/类**

- `MESAPP/MainForm.cs`：删除已迁移的线程字段、Dispatcher 分支和旧路径。
- `ComModule/EndPort*.cs`、`ComUnit*.cs`：旧实现改为 Adapter 或标记仅兼容读取。
- `Enity/ALogHelper.cs`、`LogModule/Logger_Data.cs`：删除独立无界日志线程。
- `MESAPP/Program.cs`、启动配置：移除旧开关的默认装配。

**新增文件**

- `docs/operation-runbook.md`
- `Tests/Acceptance/*`
- `tools/hardware-smoke.md`（如仓库允许工具文档）

**验收标准**

- 旧路径连续观察至少一个完整班次；关键回放与新路径数据一致。
- 关闭/强制异常/断网 72 小时测试无数据丢失、无半文件、无残留线程。
- 关闭应用在配置 drain 时间内退出；不再出现强制终止线程调用。
- 现场验收签字后才移除旧版本；旧可执行和配置保留一个发布周期。

**回滚方式**：发布包保留 legacy 二进制/配置；恢复旧开关和旧版本目录。

**预估**：5～8 人日。

**总量估算**：约 63～100 人日（不含长期现场值班）。按 1 名高级工程师 + 1 名熟悉设备的工程师并行、包含联调和回归，建议按 12～18 周做管理预算；若必须进程外热替换，再预留 1～2 周。

---

# 11. 风险与坑清单（结合本仓库）

1. **同一 PLC 双连接是最先要消掉的风险**：不要先做“插件化 UI”而继续让 `EndPort_Signal` 和 `EndPort_Mes` 各自连接。
2. **`EndPort.Close/Connect` 的现有状态机不能直接当热配置 API**：`Close` 置 `IsAlive=false`，`Connect` 未恢复该标志；运行时改配置后可能线程退出。
3. **`ComUnit` 与 `BaseCom` 类型/序列化绑定很深**：`[Serializable]`、`BinaryFormatter`、公开 `EndPort` 字段和 `AddrInfo` 都会让插件边界变脆；不要直接把同一个 `ComUnit` 跨 AppDomain 传递。
4. **内嵌 DLL 与 `Private=False` 会造成版本错觉**：`MESAPP/MESAPP.csproj:183-230` 把旧 DLL 嵌入程序，项目引用又不复制；插件目录必须用哈希和版本校验，禁止只看文件名。
5. **静态事件会造成热卸载泄漏**：`ALogHelper` 的静态事件、`LoginManager` 事件和 `EndPort` 事件都可能把 View/插件保持存活。
6. **同步 `Invoke` 会把 Worker 卡在 UI 上**：现有大量 `Invoke`（1.B.4）；切换为快照批量发布，不直接在业务线程同步等待 UI。
7. **`MessageBox` 不能从后台线程弹**：`Enity/ALogHelper.cs:84-104` 受任意调用线程影响，可能阻塞采集或出现无序模态窗口。
8. **MES 15 秒超时会拖垮周期**：`MesMoudle/HttpUtil.cs:113-137` 的 `Post` 超时远大于 250 ms 周期；必须在 mes worker 异步化，并用状态/结果消息回写 PLC。
9. **MES 请求的 tradeId 不是并发安全的**：`MesMoudle/MesInterface.cs:297-300` 是共享 `Random`；迁移时应生成稳定 GUID 或带单调序号的 idempotency key。
10. **离线补传不能只删文件**：`MESAPP/MainForm.cs:4613,4637` 在发送调用后马上删除；必须依据结果码、响应和本地状态。
11. **日志不是“无成本”的旁路**：`Logger_Data` 在业务线程中只入队，但队列无界且由单独线程写 CSV；磁盘慢时内存会持续增长。
12. **PLC 线程持有 `_SafeLock` 执行全部功能**：`ComModule/EndPort_Signal.cs:129-136`、`ComModule/EndPort_Mes.cs:131-138`；配置修改和写入等待会被长周期放大。
13. **当前部分数据库功能实际上是不可用路径**：`MysqlClient` 初始化注释在 `MESAPP/MainForm.cs:200-201`，但按钮仍做 `MysqlClient != null` 分支；迁移前要决定是恢复还是删除，而不是新架构中继续假装可用。
14. **`BinaryFormatter` 的停用风险**：当前 `EndPort.Load/Save` 和配置克隆依赖它（`ComModule/EndPort.cs:324-360`）；新插件边界应使用只读 DTO/JSON，不得把旧对象图传给插件。
15. **无 Git 是实际交付风险**：没有可审计的基线，必须先在实施前建立版本控制或完整备份和变更记录，否则“回滚方式”不可验证。

---

# 12. 测试与验收策略

## 12.1 仿真驱动

每种设备和外部接口至少一个 Simulated 实现：

- `SimulatedPlcChannel`：可脚本化心跳、扫码上升沿、握手位、超时、断线、地址级读写记录。
- `SimulatedMesTransport`：可按接口返回成功、业务失败、5xx、超时、重复请求和延迟响应。
- `SimulatedSocketServer`：可注入客户端连接、命令、断线和无序回调。
- `SimulatedClock`：确定性推进 250 ms 周期、重试和超时，禁止靠真实 sleep 做单元测试。

仿真器必须能无硬件启动完整“扫码 -> MES 校验 -> PLC 结果 -> 黑板上屏”闭环。

## 12.2 单写者不变量断言

- 设备通道记录 `OwnerWorkerId + OwnerThreadId + GenerationId`；非所有者调用或旧代次写直接失败。
- Feature 记录绑定 Worker/代次；生命周期和状态修改在错误线程发生时，测试断言失败。
- 写请求日志记录 `(channel, address, atomicGroup, correlationId, sequence)`，验证同一物理 PLC 没有跨 Worker 交错。
- 用 `ThreadStatic`/上下文标记检查功能内部没有自行创建后台任务或 Timer。

## 12.3 挂载/卸载压力

- 对同一功能反复 Mount/Unmount 1000 次。
- 每次记录：Worker 数、Activity/后台任务、线程、句柄、Slot、事件订阅、订阅方弱引用、黑板分区、内存分配和消息队列长度。
- 结束后强制 GC 并比较基线；程序集替换另按进程重启次数统计，不把“引用归零”冒充真正 DLL 卸载。
- 注入 Mount 超时、PrepareStop 超时、Stop 不发完成、功能抛异常和依赖断开。

## 12.4 断线重连与背压

- PLC：随机断线、半包、连接拒绝、响应延迟、重连代次错乱；验证旧回调丢弃、无重复写。
- MES：断网、5xx、响应超时、重复 transId、进程重启；验证 outbox 至少一次语义和业务幂等。
- 队列：生产者持续高于消费者能力；验证选择正确的 `Reject/Coalesce/Persist`，无内存线性增长。
- 反向压力：UI 卡顿 10 秒时 PLC 周期仍满足目标，UI 只显示旧质量码，不阻塞 Worker。

## 12.5 节拍达标

当前配置基线是 250 ms。验收建议先使用以下临时判据，最终数值需要现场确认：

- 正常仿真压力下，PLC 周期 p99 ≤ 250 ms；
- 单次读写超时触发时，必须在 250 ms 周期内发布 `Stale/Bad`，不等待 15 秒 MES；
- 72 小时测试中不出现未记录的超期；周期超期必须有告警和 `SkippedTicks`。
- UI 快照刷新默认 100 ms；日志/表格一帧只做批量更新，主线程单次处理目标 <16 ms。

## 12.6 回归矩阵

| 场景 | 最小判据 |
|---|---|
| 无硬件 | 仿真通道完成全部基本流程，UI 可启动 |
| PLC 断线/恢复 | 不崩溃、旧代次不污染、恢复后质量码 Good |
| MES 断线/恢复 | 关键数据不丢，重复请求有幂等结果 |
| Feature 抛异常 | Worker 继续健康运行，故障被熔断/隔离 |
| 满载队列 | 有明确背压，UI/MES 不拖死 PLC |
| 关闭 | drain 在配置时间内完成，无强制杀线程 |
| 1000 次装配 | Slot/订阅/句柄回到基线 |
| 现场硬件 | 真实 OMRON EIP 握手、扫码、上下料、进站/出站对账一致 |

---

# 13. 开放问题与我需要你确认的决策点

1. **热插拔级别**：首期是否接受“实例可 Mount/Unmount，DLL 替换需重启”？默认接受；不接受则进入进程外方案。
2. **PLC 所有权**：是否允许把两个逻辑端口合并为一个 Worker/单一物理连接？默认允许；不允许则必须增加跨线程设备写仲裁器，且仍需证明 PLC 请求语义。
3. **MES 降级策略**：关键追溯在断网时是否 fail-closed？默认是；非关键状态/报警进入本地持久 outbox，恢复后重传。
4. **安全态**：需提供 PLC 地址、结果握手、允许的 drain 时间和设备侧联锁说明；默认软件只完成逻辑 drain，不擅自清零输出。
5. **迁移约束**：是否固定在现有 .NET Framework 4.8/WinForms 和第三方二进制上完成第一阶段？默认是；另需确认团队人数、现场硬件测试窗口和 7x24 停机预算。

