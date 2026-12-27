# PCL Lite

这是Lite版的PCL。

基于 [Meloong-Git/PCL](https://github.com/Meloong-Git/PCL) **2.14.0** 精简制作的轻量化第三方 Minecraft 启动器，单文件仅约 **1.12 MB**。

## 主要特性

- **纯离线启动**：仅保留离线账号登录，移除正版、外置与统一通行证登录页
- **核心与 Mod 下载**：保留原版游戏安装（含 Fabric / Forge / NeoForge / OptiFine）与 **Modrinth** Mod 下载
- **极简界面**：顶栏仅保留「启动 / 下载」，移除全局设置（使用默认配置，单版本配置在「版本设置」中调整）
- **完全精简**：移除联机、背景音乐、帮助库、百宝箱、彩蛋、自定义主页、自动更新与遥测
- **数据隔离**：使用独立目录 `PCLLite\`、缓存 `%TEMP%\PCLLite\`、注册表 `HKCU\Software\PCLLite`，与原版 PCL 互不冲突
- **单文件压缩**：纯托管 C# GZip 内存解压启动壳，无临时文件释放、无 UPX 壳

## 构建方式

需要 `.NET Framework 4.8` 与 Visual Studio / MSBuild：

```powershell
# 1. 编译内层主程序（生成 PCL.Core.exe）
msbuild "Plain Craft Launcher 2\Plain Craft Launcher 2.vbproj" -t:Rebuild -p:Configuration=Release -p:Platform=AnyCPU

# 2. 编译启动壳并自动 GZip 压缩内嵌载荷（生成 bin\PCL Lite.exe）
msbuild "PCLLiteStub\PCLLiteStub.csproj" -t:Restore,Rebuild -p:Configuration=Release -p:Platform=AnyCPU
```

## 版权与声明

- 本项目为第三方基于 [Plain Craft Launcher 2 (PCL)](https://github.com/Meloong-Git/PCL) 2.14.0 二次修改精简的产物，**非官方版本**。
- 原项目版权归 **龙腾猫跃 / 成都瓜皮龙科技有限公司** 所有（Copyright © 成都瓜皮龙科技有限公司），请遵守仓库内的 [LICENCE](LICENCE)。
