# Unturned 指令自动补全

## 下载与安装

[![查看新版](docs/download-test.svg)](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases/tag/v0.2.0)

**[下载 0.2.0 测试版安装包](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases/download/v0.2.0/Unturned-Command-Autocomplete-0.2.0.zip)** · [查看 0.2.0 发布说明与源码](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases/tag/v0.2.0) · [下载 0.1.9 安装包](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases/download/v0.1.9/Unturned-Command-Autocomplete-0.1.9.zip) · [下载 0.1.7 安装包](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases/download/v0.1.7/Unturned-Command-Autocomplete-0.1.7.zip) · [下载 0.1.3 安装包](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases/download/v0.1.3/Unturned-Command-Autocomplete-0.1.3.zip)

**[创意工坊订阅（版本见改动说明，需手动安装）](https://steamcommunity.com/sharedfiles/filedetails/?id=3833645617)**

创意工坊版本以[改动说明](https://steamcommunity.com/sharedfiles/filedetails/changelog/3833645617)为准。订阅并等待 Steam 下载完成后，退出游戏，将整个 `CommandAutocomplete` 文件夹手动复制到游戏的 `Modules` 目录。GitHub 提供 0.2.0 测试版安装包和源码。

> **工坊安装提示：** 仅订阅不会自动启用模组。工坊更新后仍需重新复制安装；取消订阅不会移除已经复制到游戏中的模块。

[完整安装步骤](#手动安装与升级) · [从源码构建](#从源码构建) · [全部版本](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases)

---

为 Unturned 聊天输入框增加原版指令和常用参数候选。输入名称、名称的一部分或编号，即可搜索物品、载具、在线玩家与地图地点，按 Tab 补全或循环切换，减少手动查编号和输入长指令的步骤。

这是独立制作的非官方客户端模组，服务器无需安装。补全只修改聊天框中的文字，Enter 仍按游戏原有规则发送或执行，模组不会自动执行指令或提供管理员权限。

## 主要功能

- **指令补全：**输入 `/` 或 `@` 开头的原版指令，显示可匹配的候选。
- **名称与编号搜索：**支持当前资源中已有的中文名、英文名、内部名称和编号，不区分英文大小写；中文搜索取决于资源是否提供相应翻译。
- **拼音搜索**
  从 0.2.0 起，已有中文名称的资源和地图地点支持无声调全拼和首字母。原名称与编号匹配优先。
- **参数补全：**按指令识别物品、载具、玩家、地图地点等参数；选中后填入原版指令需要的值。
- **键盘切换：**光标位于输入末尾且没有选中文字时，按 Tab 填入或切换下一项，按 Shift+Tab 切换上一项。修改文字后重新搜索。
- **鼠标点选：**左键只填入候选。悬停底纹与 Tab 选中箭头可以同时显示。
- **候选浏览：**鼠标在候选区时用滚轮逐行浏览，或拖动右侧滚动条。底部显示当前可见范围，名称过长时可悬停看全。按 Tab 会继续原来的切换顺序并显示新选中项。
- **玩家名单更新：**尚未选择时，约每秒随在线玩家变化刷新；已开始切换时保留原列表，修改文字或重开聊天后使用最新名单。
- **可移动候选框：**默认在输入框正下方并左侧对齐，拖动标题栏调整位置，图钉可锁定或解锁。本次游戏中保留位置与锁定状态，重启后恢复默认。

资源名称与编号来自游戏当前已加载内容，不依赖一份固定的网上编号表。

## 支持范围

| 项目 | 当前范围 |
|---|---|
| 安装与构建环境 | Windows |
| 游戏模式 | 单人游戏，以及未启用BattlEye反作弊系统的服务器 |
| 安装位置 | 玩家客户端的 `Modules` 目录；服务器无需安装 |
| 指令来源 | 原版指令；Rocket、OpenMod等服务器插件增加的指令暂不支持 |
| 资源 | 当前已加载且能被原版指令引用的资源。兼容性取决于地图和其他模组组合 |
| 权限 | 遵循游戏和服务器原有权限，补全不改变权限要求 |

这是客户端代码模块，可从 [GitHub版本发布页（Releases）](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases)获取安装包，或从[创意工坊条目](https://steamcommunity.com/sharedfiles/filedetails/?id=3833645617)订阅下载。工坊只负责下载文件，安装仍需按下方步骤手动复制到游戏的 `Modules` 目录。

## 手动安装与升级

### 从 GitHub 安装包安装

1. 退出游戏，下载并完整解压 [0.2.0 测试版安装包](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases/download/v0.2.0/Unturned-Command-Autocomplete-0.2.0.zip)。
2. 在Steam库中右键Unturned，选择“管理”→“浏览本地文件”，找到包含 `Unturned.exe` 与 `Unturned_Data` 的游戏目录。
3. 打开游戏目录下的 `Modules` 文件夹；不存在时新建。升级时，先将旧的整个 `CommandAutocomplete` 文件夹移到 `Modules` 外备份，避免混用版本。
4. 把解压包中 `Modules` 内的整个 `CommandAutocomplete` 文件夹复制进去。
5. 从Steam选择未启用BattlEye的启动方式进入游戏，打开聊天，输入 `/gi` 检查候选并按Tab。

安装完成后，游戏目录内应有：

```text
Modules/CommandAutocomplete/CommandAutocomplete.dll
Modules/CommandAutocomplete/CommandAutocomplete.module
```

安装不替换游戏程序、其他模组或存档。卸载时退出游戏，把整个 `CommandAutocomplete` 文件夹移到游戏 `Modules` 外即可；恢复时再将完整文件夹放回。

### 从创意工坊订阅后安装

1. [订阅本工坊条目](https://steamcommunity.com/sharedfiles/filedetails/?id=3833645617)，等待 Steam 下载完成，然后退出游戏。
2. 在安装 Unturned 的 Steam 库中找到以下文件夹；`3833645617` 是本条目的固定编号：

   ```text
   steamapps/workshop/content/304930/3833645617/CommandAutocomplete
   ```

3. 在 Steam 库中右键 Unturned，选择“管理”→“浏览本地文件”，找到游戏目录。升级时，先将旧的整个 `Modules/CommandAutocomplete` 文件夹移到 `Modules` 外备份，避免并存两版。
4. 将上面下载目录中的整个 `CommandAutocomplete` 文件夹复制到游戏的 `Modules` 目录；不要复制整个编号文件夹。最终文件位置与上方 GitHub 安装方式相同。
5. 选择未启用 BattlEye 反作弊系统的方式启动游戏，打开聊天，输入 `/gi` 并按 Tab 检查补全。服务器无需安装。

**工坊更新与卸载：** Steam 更新的是工坊下载目录中的文件，已经复制到游戏 `Modules` 的副本不会自动同步。更新后需退出游戏并重新复制完整模块文件夹；取消订阅不会卸载已复制的副本。卸载时退出游戏，将整个 `Modules/CommandAutocomplete` 文件夹移到 `Modules` 外。

## 使用示例

| 输入与操作 | 效果 |
|---|---|
| 输入 `/gi`，按Tab | 补全为 `/Give`；指令名大小写以候选显示为准 |
| 输入 `/Give maple`，按Tab选择所需物品 | 将搜索词替换为该物品的有效编号 |
| 输入 `/Give fengmu` 或 `/Give fmbq` | 在已有中文名称的物品里按全拼或首字母搜索 |
| 输入 `/Give 中文物品名` | 搜索已加载资源中提供该中文名的物品 |
| 输入 `/Vehicle 名称片段` | 搜索载具候选 |
| 输入 `/Kick 玩家名片段` | 搜索当前在线玩家，选中后填入Steam玩家编号 |
| 输入 `/Teleport 地点名片段` | 搜索当前地图正式命名的地点 |

指令名与第一个参数之间使用空格，后续参数依原版规则使用 `/` 分隔，例如 `/Give 玩家名/物品名/数量`。数量、经验、时间、坐标和自由文本由玩家自行填写。

在输入末尾使用补全。候选最多保留256项，同时最多显示8行；候选太多时，继续输入以缩小范围。

## 已知限制

- 暂不支持在指令中间按光标位置补全。
- Shift+Tab可能与Steam叠加界面快捷键冲突。
- 若资源没有中文翻译或英文名称已被汉化覆盖，模组不会生成缺失的名称，可尝试内部名称或编号。
- 已开始 Tab 切换时，列表中暂留的离线玩家会在选择时跳过。修改文字或重开聊天可刷新名单。
- 游戏更新可能改变接口，需要重新构建并复测；暂不承诺跨版本兼容。

## 版本说明

**0.2.0 拼音搜索测试版**

- 已有中文名的物品、载具等资源和地图地点支持无声调全拼和首字母搜索。
- 例如 `/give fengmu` 可以搜索枫木系列，`/give fmbq` 可以匹配名称为「枫木步枪」的物品。首字母至少输入两位。
- 原名称和编号命中优先。选中候选后仍填入原版指令使用的编号或名称。

[查看 0.1.9 发布说明](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/releases/tag/v0.1.9)

## 从源码构建

需要已合法安装Unturned的Windows电脑。游戏依赖程序集从本机游戏目录读取，不随仓库或下载包分发。

在仓库根目录打开PowerShell，把下列示例中的游戏路径替换为实际位置：

```powershell
& '.\work\build.ps1' -GamePath 'C:\Program Files (x86)\Steam\steamapps\common\Unturned'
```

构建脚本使用Windows自带的.NET Framework C#编译器。模组输出到 `outputs/CommandAutocomplete-0.2.0/Modules/CommandAutocomplete`，退出游戏后按上面的步骤复制安装。

构建会内嵌仓库中的 `src/Pinyin.tsv`。如需重新生成，请将 [Unihan 17.0.0 数据](https://www.unicode.org/Public/17.0.0/ucd/Unihan.zip) 下载为 `sources/pinyin/Unihan-17.0.0.zip`，再运行 `python work/generate-pinyin-data.py`。读音数据许可见 [第三方声明](THIRD_PARTY_NOTICES.md)。

## 问题反馈与贡献

欢迎在[问题反馈页（Issues）](https://github.com/xiaohoa232/Unturned-Command-Autocomplete/issues)报告问题或提出改进建议。请提供：

- 游戏版本与模组版本；
- 单人或服务器环境，是否启用BattlEye；
- 输入示例、操作步骤、预期结果与实际结果；
- 必要时提供 `Logs/Client.log` 中带 `[CommandAutocomplete]` 的相关日志行。

发布日志前请遮住与问题无关的玩家编号、服务器地址及其他个人信息。欢迎贡献代码、文档或复现步骤；代码修改请说明行为变化及验证结果。

## 许可与非官方声明

版权署名为 `Copyright (c) 2026 xiaohao232`。

本项目有权授权的自制代码采用 MIT 许可证。此授权不包含 Unturned 游戏程序、资源或其他第三方内容，也不撤销任何适用的上游许可限制。

你可以使用、修改、再发布和商用获此授权的代码，但须保留版权与许可声明；不要求公开修改后的源码。具体条款见 [LICENSE](LICENSE)。

**AI 生成说明**

本项目的自制代码、构建与测试脚本，以及项目介绍和使用说明，均由 OpenAI 的 Codex 人工智能编程助手根据 `xiaohao232` 提出的需求生成，并按其反馈修改和完善。`xiaohao232` 是项目发起者，负责提出需求、确认功能方向与授权方式。

仓库和下载包不附带游戏依赖程序集或官方参考源码。Unturned由Smartly Dressed Games Ltd.开发；该公司是游戏开发商，保留其法定英文名称。本项目与该公司无关联，未获其认可。名称中的Unturned仅用于说明适配的游戏，不用于表明官方来源、商业品牌或官方授权。
