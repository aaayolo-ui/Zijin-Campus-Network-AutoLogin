# 紫金校园网自动登录

紫金校园网自动登录提供中文界面的 Windows 10/11 x64 托盘应用和 Windows、macOS、Linux 命令行工具。两个入口共用 ePortal 认证代码，直连已确认的紫金学院门户 `http://172.21.2.10:8080`。托盘应用支持网络变化触发、定时登录和当前用户登录时启动。

本软件面向**南京理工大学紫金学院校园网**，由个人维护。仓库提供源码，Windows 安装包需要自行构建。

基于 [Len-CN/CampusPortalAutoLogin](https://github.com/Len-CN/CampusPortalAutoLogin) 1.0.5 修改。校园网账号填写身份证号，密码填写当前校园网密码，运营商选择已购买的服务。新配置默认中国联通，也可选择中国移动、中国电信或门户另行提供的校园网服务。

- 密码使用 Windows DPAPI `CurrentUser` 加密保存在本机。
- 验证码或运营商附加凭据需要在浏览器中人工完成。
- 日志脱敏，只保留最近一轮探测与登录，下一轮覆盖。

## 使用

如已自行构建 Windows 便携包，解压后双击 `CampusPortalAutoLogin.exe`，从托盘进入设置。填好账号和密码，选中已购买的运营商。用「测试登录」查看状态，然后按需勾选「开机自启」「网络变化后登录」和「自动检测」，最后保存。

命令行工具使用 [.NET 8 运行时](https://dotnet.microsoft.com/download/dotnet/8.0)。进入命令行发布目录后执行：

```text
dotnet CampusPortalAutoLogin.Cli.dll status
dotnet CampusPortalAutoLogin.Cli.dll login unicom
```

`status` 只查询校园门户认证状态。`login` 只在门户要求登录时获取凭据，密码输入不回显。中国移动使用 `mobile`，中国电信使用 `telecom`。无人值守时可由调用环境注入 `CAMPUS_USER_ID` 和 `CAMPUS_PASSWORD`。命令行执行一次即可由系统调度器定期调用。

Windows 或其他系统如果要从源码运行命令行工具：

```text
dotnet run --project src/CampusPortalAutoLogin.Cli -- status
```

已认证状态以校内门户的反馈为准。学校若更换门户或出现验证码，请按校园网网页提示处理。校方门户使用 HTTP，程序仅向配置的紫金学院门户地址提交凭据。

## 构建

需要 .NET SDK 8 或更高版本，以及 Inno Setup 6。构建脚本只使用官方 NuGet 源，并生成包含 .NET 运行时的 `win-x64` 自包含安装包：

```powershell
.\scripts\build.ps1
```

如未自动找到 `ISCC.exe`：

```powershell
.\scripts\build.ps1 -IsccPath 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
```

脚本依次执行 `dotnet restore`、解决方案 Release 构建、项目自带的 custom test harness、`dotnet publish` 和 Inno Setup 编译。发布目录为 `artifacts\publish\win-x64`，安装程序输出到 `artifacts\installer`。任何命令失败时脚本返回非零。

仅构建和测试无需安装 Inno Setup：

```powershell
dotnet restore CampusPortalAutoLogin.sln
dotnet build CampusPortalAutoLogin.sln -c Release --no-restore
dotnet run --project tests/CampusPortalAutoLogin.Tests -c Release --no-build
```

离线测试使用合成门户页面和模拟 HTTP 响应，不需要真实校园网账号。仓库不包含本机配置、真实门户页面、运行日志、设计参考包或构建产物。

## 文档

- [使用说明](docs/使用说明.md)
- [配置说明](docs/配置说明.md)
- [隐私说明](docs/隐私说明.md)
- [已知限制](docs/已知限制.md)
- [协议说明](docs/协议说明.md)

发布前须在真实校园网完成手工验收；验证码只能在原门户浏览器页面人工输入。

## 许可与第三方内容

Copyright (c) 2026 Len-CN。2026-11-28 修改版提取了共享协议库、添加命令行入口并适配紫金门户直连及认证状态检查。未引入第二个参考仓库的源码。

本项目的原创代码、文档、图标及其他原创素材统一采用 **GNU General Public License v3.0（GPL-3.0-only，仅第 3 版）**，完整条款见 [LICENSE](LICENSE)。允许依照许可证使用、修改、分发和商业使用；分发修改版或其他受 GPL 覆盖的作品时，须遵守相应的源码提供、版权声明保留及相同许可要求。本项目不提供任何担保。

第三方文件和依赖保留各自的许可及署名要求，详见 [第三方说明](THIRD_PARTY_NOTICES.md)。
